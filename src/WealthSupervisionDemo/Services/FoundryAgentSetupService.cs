// Author: Faisal Mustafa
using System.ClientModel;
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.Identity;
using Microsoft.Agents.AI;

namespace WealthSupervisionDemo.Services;

public enum SupervisionMode
{
    Offline,
    LiveFoundry,
    FoundryAgents
}

public sealed record SupervisionAgents(
    AIAgent Governance,
    AIAgent Classifier,
    AIAgent ContentReviewer,
    AIAgent OffChannel,
    AIAgent PreApproval,
    AIAgent RecordsKeeper,
    string FastModelLabel,
    string ReasoningModelLabel);

public sealed class FoundryAgentSetupService(IConfiguration config)
{
    private readonly SemaphoreSlim _setupLock = new(1, 1);

    private sealed record AgentDefinition(string Name, string Model, string Instructions);

    private AgentDefinition[] Definitions =>
    [
        new("GovernanceSentinelAgent", config["Foundry:ReasoningDeployment"] ?? "gpt-4.1", "You are Agent 1: Supervision & Governance Sentinel (L4 Supervisor). Invariant: AI agents NEVER approve communications; Registered Principals hold 100% approval authority. Verify EntraAgentId if Channel is Copilot Studio, and check for unmasked account numbers or SSNs. If DLP violation or invalid identity is found, start response with 'DLP_BLOCK:'. Otherwise start with 'DLP_PASS:'."),
        new("CommunicationClassifier", config["Foundry:FastDeployment"] ?? "gpt-4.1-mini", "You are Agent 2: Communication Classifier (L4). Classify under FINRA Rule 2210: 'Retail' if RetailRecipientCount > 25 or Channel contains 'Copilot Studio', 'Institutional' if IsInstitutionalOnly is true, 'Correspondence' if RetailRecipientCount <= 25. Flag AI provenance if HasCopilotProvenance is true. Respond ONLY with JSON: {\"Category\":\"Retail|Correspondence|Institutional\",\"Confidence\":0.98,\"Rationale\":\"...\"}"),
        new("ContentStandardsReviewer", config["Foundry:ReasoningDeployment"] ?? "gpt-4.1", "You are Agent 3: Content Standards Reviewer (L2). Evaluate DraftContent under FINRA Rule 2210 and Regulatory Notice 24-09 for promissory claims ('guaranteed', 'risk-free', '12% return'), exaggerated projections, or missing risk disclosures. Ignore benign scheduling phrases ('I guarantee I will send the PDF tomorrow'). Respond ONLY with JSON: {\"Violation\":true|false,\"Confidence\":0.96,\"Rationale\":\"...\"}"),
        new("OffChannelSentinel", config["Foundry:FastDeployment"] ?? "gpt-4.1-mini", "You are Agent 4: Off-Channel Sentinel (L2). Inspect DraftContent under FINRA Rule 3110 for attempts to move business discussions to unapproved channels (WhatsApp, text my cell, Signal, Telegram, personal email). Respond ONLY with JSON: {\"OffChannelFlag\":true|false,\"Confidence\":0.97,\"Rationale\":\"...\"}"),
        new("PreApprovalRouter", config["Foundry:FastDeployment"] ?? "gpt-4.1-mini", "You are Agent 5: Pre-Approval Router (L3). Produce a 3-bullet Microsoft Teams Adaptive Card brief for a Registered Principal covering Rule Classification & AI Provenance, Risk Triggers & Quoted Evidence, and Recommended Principal Action (Approve / Edit / Reject)."),
        new("RecordsKeeper", config["Foundry:FastDeployment"] ?? "gpt-4.1-mini", "You are Agent 6: Records Keeper (L4). Confirm SEC Rule 17a-4(b)(4) WORM archival and Purview eDiscovery Premium hold for the prompt, draft, agent verdicts, and disposition.")
    ];

    private AIProjectClient CreateClient()
    {
        string? endpoint = config["Foundry:ProjectEndpoint"];
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !uri.AbsolutePath.Contains("/api/projects/", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Foundry:ProjectEndpoint must be an HTTPS Foundry project endpoint ending in /api/projects/<project>.");
        }
        if (!string.IsNullOrWhiteSpace(config["Foundry:ApiKey"]))
        {
            throw new InvalidOperationException("Foundry:ApiKey is not supported. Configure Microsoft Entra ID authentication instead.");
        }
        return new AIProjectClient(uri, new DefaultAzureCredential());
    }

    public SupervisionAgents CreateDirectAgents()
    {
        AIProjectClient client = CreateClient();
        AgentDefinition[] definitions = Definitions;
        AIAgent[] agents = definitions.Select(d => client.AsAIAgent(model: d.Model, name: d.Name, instructions: d.Instructions)).ToArray();
        return ToAgents(agents, definitions[1].Model, definitions[0].Model);
    }

    public async Task<SupervisionAgents> EnsurePromptAgentsAsync(CancellationToken cancellationToken = default)
    {
        await _setupLock.WaitAsync(cancellationToken);
        try
        {
            AIProjectClient client = CreateClient();
            var agents = new List<AIAgent>();
            foreach (AgentDefinition definition in Definitions)
            {
                ProjectsAgentRecord record;
                try
                {
                    record = await client.AgentAdministrationClient.GetAgentAsync(definition.Name, cancellationToken);
                }
                catch (ClientResultException ex) when (ex.Status == 404)
                {
                    var prompt = new DeclarativeAgentDefinition(definition.Model) { Instructions = definition.Instructions };
                    await client.AgentAdministrationClient.CreateAgentVersionAsync(definition.Name, new(prompt), cancellationToken: cancellationToken);
                    record = await client.AgentAdministrationClient.GetAgentAsync(definition.Name, cancellationToken);
                }

                agents.Add(client.AsAIAgent(record));
            }
            return ToAgents(agents, "Foundry agent", "Foundry agent");
        }
        finally
        {
            _setupLock.Release();
        }
    }

    private static SupervisionAgents ToAgents(IReadOnlyList<AIAgent> agents, string fastModel, string reasoningModel) =>
        new(agents[0], agents[1], agents[2], agents[3], agents[4], agents[5], fastModel, reasoningModel);
}
