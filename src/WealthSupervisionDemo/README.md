# Agentic Supervision for Wealth Management Communications
**Microsoft Foundry • .NET Agent Framework • Blazor Server Command Center**

### Author: Faisal Mustafa

> **Demo only:** The principal queue and audit vault are in-memory collections. Their contents can disappear when the app restarts or scales, and the demo does not configure immutable WORM storage or Purview eDiscovery holds. Do not use real client information or rely on this demo for regulatory compliance.

> **Core Compliance Invariant:** **Zero Agent Approval Authority** — AI agents classify, score regulatory risk, enforce Data Loss Prevention (DLP), route drafts, and compile immutable records, while **Registered Principals retain 100% of approval authority** in accordance with FINRA Rules 2210 and 3110, FINRA Regulatory Notice 24-09, and SEC Rule 17a-4.

<p align="center">
  <a href="https://portal.azure.com/#create/Microsoft.Template/uri/https%3A%2F%2Fraw.githubusercontent.com%2Ffmustaf%2FFoundry-Projects%2Fmain%2Fsrc%2FWealthSupervisionDemo%2Finfra%2Fazuredeploy.json"><img src="https://aka.ms/deploytoazurebutton" alt="Deploy to Azure"></a>
</p>

<p align="center">
  <a href="#deploy-the-demo-to-azure">Azure deployment instructions</a>
</p>

---

## Table of Contents
1. [Executive Overview & Regulatory Anchors](#1-executive-overview--regulatory-anchors)
2. [End-to-End Solution Architecture](#2-end-to-end-solution-architecture)
3. [Multi-Agent Roster & Orchestration Pattern](#3-multi-agent-roster--orchestration-pattern)
4. [Prerequisites & Local Environment Setup](#4-prerequisites--local-environment-setup)
5. [Step-by-Step Blazor Application Setup](#5-step-by-step-blazor-application-setup)
6. [Configuring Live Microsoft Foundry vs. Offline Demo Mode](#6-configuring-live-microsoft-foundry-vs-offline-demo-mode)
7. [Panel Presentation Demo Walkthrough](#7-panel-presentation-demo-walkthrough)
8. [Code-to-Architecture Traceability Matrix](#8-code-to-architecture-traceability-matrix)

---

## 1. Executive Overview & Regulatory Anchors

Financial advisors across wealth management firms increasingly draft client emails, meeting recaps, and market commentary using **Microsoft 365 Copilot** and **Copilot Studio** agents. Legacy compliance engines rely on blunt lexicon-based keyword sampling of ~3% of communications—creating a **97% blind spot**, drowning supervisory principals in false positives, and leaving firms exposed to nine-figure regulatory penalties.

This reference implementation replaces 3% keyword sampling with **100% event-driven multi-agent supervision** anchored to four core regulations:

| Regulatory Standard | Scope & Requirement | Architectural Enforcement in This Solution |
| :--- | :--- | :--- |
| **FINRA Rule 2210** | Communications with the Public (*Correspondence* $\le 25$ retail vs. *Retail* $> 25$ retail vs. *Institutional*). Requires fair, balanced content and pre-use Principal approval for retail outreach. | **Agent 2** classifies rule category; **Agent 3** checks promissory language and risk disclosures; **Agent 5** hard-locks Retail drafts until a Registered Principal approves in Teams. |
| **FINRA Rule 3110** | Internal Supervision & Written Supervisory Procedures (WSPs). Requires active surveillance of correspondence and detection of unapproved off-channel messaging. | **Agent 4** detects WhatsApp/SMS/personal email migration hints; clean 1-to-1 correspondence routes to a **Post-Use Principal Surveillance Log** (never agent-approved). |
| **FINRA Regulatory Notice 24-09** | Generative AI & Large Language Models. Confirms securities rules are technology-neutral and require governance, provenance tracking, and explainability for AI-generated content. | **Agent 2** flags M365 Copilot / Copilot Studio AI provenance; **Agent 1** enforces a `< 85%` confidence Fail-Closed gate and logs full model rationales. |
| **SEC Rule 17a-4** | Books & Records Preservation. Requires 3-to-6+ year retention in non-rewriteable, non-erasable (WORM) or audit-trailed storage including prompts and responses. | **Agent 6** models audit capture in an in-memory demo vault; durable retention, WORM controls, and Purview holds are not implemented. |

---
## Context on main issues & ROI

- US broker-dealer and RIA with **7,500 advisors**.
- Advisors already use Microsoft 365 Copilot for client emails, meeting recaps and market commentary. A client-facing Copilot Studio agent is ready to pilot.
- Supervision is still legacy keyword sampling of only **3%** of communications, which leaves a **97% blind spot**.
- Proposed solution: governed multi-agent orchestration on Microsoft Foundry and the .NET Agent Framework.
  - Coverage goes from 3% to **100%**.
  - Audit trails are immutable (SEC 17a-4).
  - Registered Principals keep **100% of approval authority**.
- Three questions an examiner will ask:
  1. Who checked it?
  2. Who approved the exact version?
  3. What will we show an examiner?
- Regulatory frame: FINRA 2210 and 3110, Notice 24-09, SEC 17a-4.

## Key Problems

### 1. The advisor view: Maya, 1 of 7,500 advisors
- Advisors work at AI speed, but supervision sees only 3%. The other 97% get zero automated review.
- Compliance cannot tell which drafts Copilot wrote.
- It also cannot tell whether mandatory risk disclosures were omitted or whether a retail communication was approved before it was sent.
- The client-facing Copilot Studio pilot is blocked.
- FINRA Notice 24-09: examiners now ask how GenAI is supervised.
- Five control questions the firm must answer:
  1. What is it? (audience and rule type)
  2. Is it sound? (claims and disclosures)
  3. Who must decide? (qualified principal)
  4. Did it leave? (controlled release)
  5. Can we prove it? (books and records)

### 2. The Principal view: David, Registered Supervisory Principal
- **Noise:** more than 90% of keyword hits are false alarms. For example, "I guarantee I'll send the tax PDF tomorrow" triggers an alert. The result is hours of manual triage and minimal risk reduction.
- **Missed risk, FINRA 2210:** AI-drafted notes can include promissory or unbalanced claims. Retail outreach (>25 recipients) needs pre-use Principal approval.
- **Missed risk, off-channel and 17a-4:**
  - "Text me on WhatsApp" evades keyword lists.
  - Prompts and AI output are not captured in WORM storage.
  - Peers have paid nine-figure fines.

### 3. The regulatory view: every rule becomes a system control
The obligation does not disappear when AI drafts the communication.

| Rule | Topic | System control |
|---|---|---|
| FINRA 2210 | Communications with the public | Classify correspondence vs. retail (>25). Check for fair and balanced claims. Hard-block retail until a Principal approves. |
| FINRA 3110 | Supervision & off-channel | Apply WSPs to 100% of traffic. Detect WhatsApp/SMS migration. Route items to Principal queues. |
| Notice 24-09 | GenAI & LLM governance | Capture Copilot provenance. Audit AI reasoning rationale. Govern models under Rule 3110. |
| SEC 17a-4 | Books, records & WORM | Store prompts, drafts, rationales and decisions in immutable WORM (6-yr / 3-yr). Support eDiscovery legal holds. |

- Pilot policy: every retail item needs Principal pre-approval, even where an exception may exist.
- WSP = Written Supervisory Procedures.

### 4. The executive standoff: Elena (CCO) vs. Head of Wealth Management
- **The CCO (sponsor) needs:**
  - 100% review coverage
  - Zero unapproved retail outreach
  - Examiner-ready 17a-4 lineage
- **The Head of Wealth Management needs:**
  - To launch the client-facing Copilot Studio agent
  - +15% advisor capacity
  - No drag on advisor workflow
- **Business stakes:**
  - $38M/yr is spent on current surveillance.
  - A 9-figure cost of inaction is the risk, given peer fines for recordkeeping failures.
  - $12M/yr of Principal value can be reclaimed from false positives.
  - Advisor capacity rises by +15%.
- **Non-negotiable invariant:** AI agents classify, score and route. Registered Principals keep 100% of approval authority.

## ROI and Concrete Figures

| Step | Figure | Basis |
|---|---|---|
| 1. Volume | **75M messages/year** | 7,500 advisors × 40/day × 250 days |
| 2. Cost | **~$307.5K total AI cost/year** | 75M messages × $0.0041 each |
| 3. Benefit | **$12M Principal capacity saved** | False positives cut 70%+ |
| Return | **39x** | $12M ÷ $307.5K = 39.02x |

- Every $1 spent returns about **$39** in Principal capacity.
- **Net annual savings: $11.69M**, before counting the +15% advisor capacity lift.
- Coverage goes from 3% sampled to **100% captured and assessed**.
- False positives fall by more than 70%, from a baseline of 90%+ false alarms.
- Current surveillance spend is $38M/yr.

## Headline Takeaways
1. Supervision covers 3% of communications while advisors use AI at scale, a 97% blind spot.
2. Principals waste capacity on 90%+ false alarms and miss real FINRA 2210, 3110 and 17a-4 risks.
3. Every regulatory obligation maps to a deterministic system control.
4. About $307.5K/yr of AI unlocks $12M/yr, a 39x return, with Principals keeping 100% approval authority.

---

## 2. End-to-End Solution Architecture

Every visual box in the solution architecture maps directly to a concrete C# class, agent instance, or deterministic gate inside `SupervisionOrchestratorService.cs`.

```mermaid
flowchart LR
    M365["<b>M365 & Copilot Surface</b><br/>Outlook • Teams • Copilot Studio<br/><i>(Entra Agent ID)</i>"]
    
    A1_In["<b>Agent 1A: Governance Sentinel</b><br/><i>(L4 Supervisor — Intake Gate)</i><br/>• Validates Entra Agent ID<br/>• Blocks Account #s / SSNs (DLP)"]
    
    subgraph Parallel ["Concurrent Specialist Fan-Out (Agent Framework)"]
        direction TB
        A2["<b>Agent 2: Communication Classifier</b> <i>(L4)</i><br/>FINRA 2210 Type & Copilot AI Provenance"]
        A3["<b>Agent 3: Content Standards Reviewer</b> <i>(L2)</i><br/>Promissory Claims & Risk Disclosures"]
        A4["<b>Agent 4: Off-Channel Sentinel</b> <i>(L2)</i><br/>FINRA 3110 WhatsApp / SMS Hints"]
    end

    A1_Out["<b>Agent 1B: Governance Sentinel</b><br/><i>(Policy Gate & Fail-Closed Check)</i><br/>• Zero Agent Approval Authority<br/>• Escalates if Conf &lt; 0.85"]

    A5["<b>Agent 5: Pre-Approval Router</b> <i>(L3 HITL)</i><br/>• Hard-locks Retail & Flagged drafts<br/>• Teams Card &rarr; Principal [Approve/Edit/Reject]"]

    Log["<b>FINRA 3110 Surveillance Queue</b><br/>• Clean 1-to-1 Correspondence<br/>• Post-use Principal review log"]

    A6["<b>Agent 6: Records Keeper</b> <i>(L4 Archiver)</i><br/>• SEC Rule 17a-4 WORM Storage<br/>• Prompt + Draft + Rationales + Principal Sign-off"]

    M365 -->|1. Draft/Send Event| A1_In
    A1_In -->|2. Parallel Fan-Out| A2 & A3 & A4
    A2 & A3 & A4 -->|3. JSON Verdicts| A1_Out
    A1_Out -->|Retail or Flagged| A5
    A1_Out -->|Clean Correspondence| Log
    A5 -->|Principal Decision| A6
    Log -->|100% Capture| A6
```

---

## 3. Multi-Agent Roster & Orchestration Pattern

### Orchestration Pattern: Event-Driven Hybrid State-Graph
This solution deliberately combines three enterprise orchestration primitives via the **Microsoft Agent Framework (`Microsoft.Agents.AI.Workflows`)**:
1. **Supervisor Intake & Policy Gate (Agent 1):** Performs synchronous identity verification (**Entra Agent ID**) and **Purview Data Loss Prevention (DLP)** checks before spending specialist inference tokens, then aggregates sub-agent verdicts at fan-in.
2. **Concurrent Fan-Out / Fan-In (Agents 2, 3, and 4):** Executes classification, content standards review, and off-channel detection simultaneously via `AgentWorkflowBuilder.BuildConcurrent(...)`, reducing end-to-end latency by ~60% compared to sequential chaining.
3. **Deterministic Conditional Human-in-the-Loop (HITL) Gate (Agent 5) + Demo Archiver (Agent 6):** Models principal review and records capture, including DLP-blocked attempts. The demo vault is in memory and does not provide SEC 17a-4 WORM storage.

### Agent Roster & Model Tiering

| Agent | Autonomy | Foundry Model | Primary Responsibility & Failure Domain |
| :--- | :---: | :---: | :--- |
| **Agent 1: Supervision & Governance Sentinel** | **L4** | `gpt-4.1` + Code Gate | Supervisor control plane. Validates Entra Agent ID, blocks unmasked account numbers/SSNs (`BLOCKED_DLP`), enforces `Confidence < 0.85` **Fail-Closed** escalation, and guarantees zero agent approval authority. |
| **Agent 2: Communication Classifier** | **L4** | `gpt-4.1-mini` | Categorizes messages as *Correspondence*, *Retail*, or *Institutional* under FINRA Rule 2210 and flags M365 Copilot / Copilot Studio AI provenance under Notice 24-09. |
| **Agent 3: Content Standards Reviewer** | **L2** | `gpt-4.1` | Evaluates drafts for promissory return claims, exaggerated projections, or missing risk disclosures while suppressing benign conversational false positives (e.g., *"I guarantee I'll send the PDF"*). |
| **Agent 4: Off-Channel Sentinel** | **L2** | `gpt-4.1-mini` | Detects linguistic cues attempting to migrate client conversations to WhatsApp, personal SMS, Signal, Telegram, or personal email under FINRA Rule 3110. |
| **Agent 5: Pre-Approval Router** | **L3** | `gpt-4.1-mini` | Holds Retail and flagged drafts in pending state and generates a concise 3-bullet Microsoft Teams Adaptive Card brief for a Registered Principal to **Approve, Edit & Approve, or Reject**. |
| **Agent 6: Records Keeper** | **L4** | `gpt-4.1-mini` | Models an audit bundle in the in-memory demo vault; it does not implement immutable storage or Purview eDiscovery holds. |

---

## 4. Prerequisites & Local Environment Setup

### Deploy the demo to Azure

The **Deploy to Azure** button above opens the Azure Portal deployment form. The template creates a Windows App Service web app and a new App Service plan (or uses an existing Windows plan), Application Insights and a Log Analytics workspace, a Foundry resource and project, and `gpt-4.1` and `gpt-4.1-mini` model deployments. It configures the web app's managed identity with the Foundry User role and its project endpoint. App Service is configured to fetch the public Git repository and build and deploy `WealthSupervisionDemo.csproj` from source; this does not use or change the existing GitHub Actions workflow.

**Prerequisites**

* An Azure subscription and permission to create the requested resources and deployments. Assigning the Foundry User role to the web app requires `Microsoft.Authorization/roleAssignments/write` at the Foundry resource scope (for example, an appropriately scoped Owner or Role Based Access Control Administrator in addition to resource-creation permissions). If using an existing plan, the deployer also needs permission to use it.
* A region and subscription with Foundry, both model versions, deployment SKU, and quota available. Model deployments can fail if quota or capacity is unavailable; request quota or select an eligible region/SKU. The template defaults to model version `2025-04-14`, `GlobalStandard`, and capacity `1` for each model.
* A publicly accessible source repository and branch containing this app. The default is this repository's `main` branch; to deploy a public fork, enter its Git HTTPS URL and branch in the form. Private source repositories need a separate authenticated deployment mechanism and are not supported by this button.
* Permission under subscription policies to create the requested resources, plus any required resource-provider registrations. App Service, monitoring, and model inference can incur Azure charges; the default App Service plan is paid. Remove resources when no longer needed.

**Steps**

1. Click **Deploy to Azure** and sign in to Azure. No GitHub Actions app registration or publish profile is required for this Portal-based deployment.
2. Select your subscription and resource group, and enter a region that supports the two model deployments. Enter a globally unique web app name and Foundry resource name, and choose names for the plan, project, and Application Insights. Names are prefilled where possible. Foundry resource names must be lowercase letters, numbers, and hyphens.
3. To use an existing plan instead of creating one, supply its full resource ID in `existingAppServicePlanResourceId`. It must be a Windows plan in the selected region and subscription and support Always On. Otherwise leave the field empty and choose a new plan SKU.
4. Check the source repository and branch, review the costs and parameters, and select **Review + create**, then **Create**. Review the deployment output and the App Service **Deployment Center** logs for the source build and deployment status. If the source build has not started, use **Sync** in Deployment Center; investigate any build errors there. The Azure resource deployment succeeding alone does not establish that the app build or live Foundry calls succeeded.
5. **Enable or verify the web app's managed identity.** In the Azure portal, open **App Services** > your web app > **Identity** > **System assigned**. Set **Status** to **On** and select **Save**, or leave it enabled if already on. Note the **Object (principal) ID**. If testing a deployment slot, configure the identity on that slot. The Deploy to Azure template enables this identity; publishing application code alone does not necessarily do so.
6. **Grant the web app access to Foundry.** On the target Foundry project (or its parent Foundry resource if project-level IAM is unavailable), open **Access control (IAM)** > **Add** > **Add role assignment**. Select **Foundry User**. Under **Members**, choose **Managed identity**, select the subscription and the **App Service** identity for your web app, then review and assign. Verify an existing assignment rather than adding a duplicate. The Deploy to Azure template assigns this role on the Foundry resource it creates; if using a different project, grant access at the appropriate scope. Creating role assignments requires `Microsoft.Authorization/roleAssignments/write`; ordinary Contributor may not be sufficient.
7. **Verify configuration and allow access to propagate.** In the web app's **Environment variables / App settings**, verify that `Foundry__ProjectEndpoint` points to the intended project, in the form `https://<resource>.services.ai.azure.com/api/projects/<project>`. App Service settings override `appsettings.json`. Leave `Foundry:ApiKey` empty. Allow time for identity and role changes to propagate, and restart the web app if necessary. The existing `DefaultAzureCredential` code can use the system-assigned managed identity without a code change, client secret, or personal Visual Studio sign-in. This runtime identity is separate from the GitHub Actions deployment identity.
8. Open the App Service URL. It starts in **Offline Demo Mode**. Select **LIVE MICROSOFT FOUNDRY** for direct model calls or **LIVE AGENTS ON FOUNDRY** for named prompt agents after both models and the managed identity role assignment are ready. Wait for named-agent setup to finish, then run a synthetic test message to verify live access. If authentication still reports no response from the managed identity endpoint, investigate the App Service identity configuration and endpoint availability. If Foundry returns HTTP 403, check role assignments and scope, and any Foundry network restrictions.

> **Security and data:** This demo does not configure user authentication for the public web app. Anyone who can reach it can interact with it, switch modes, trigger creation of missing Foundry agents using the app identity, and potentially incur model charges. Restrict access before exposing it, and use synthetic data only. Monitoring may also collect application telemetry.

The button references the ARM JSON template in this repository's `main` branch. Changes to `infra/main.bicep` must be compiled into `infra/azuredeploy.json` and both files pushed before Portal users can use the updated template. Forks can supply their own public source repository URL in the form; the button itself still loads the template from the original repository. Later pushes are not automatically redeployed by this manual source integration; use Deployment Center to sync or configure a separate deployment workflow.

### Local prerequisites

* **.NET SDK:** [.NET 10.0 SDK](https://dotnet.microsoft.com/download) installed locally.
* **IDE:** Visual Studio 2026 or Visual Studio Code with the C# Dev Kit extension.
* **Azure Subscription (Optional for Live Mode):**
  * A **Microsoft Foundry** project (`https://<resource>.services.ai.azure.com/api/projects/<project>`).
  * Two model deployments in the project, named **`gpt-4.1`** and **`gpt-4.1-mini`** by default. Override `Foundry:ReasoningDeployment` and `Foundry:FastDeployment` if your deployments use different names.
  * Azure CLI authenticated (`az login`) or an appropriately authorized managed identity (used by `DefaultAzureCredential`). Named-agent setup requires permission to read and create prompt agents in the project, such as the **Foundry User** role.
  * *Note:* No Azure connectivity is required to run in **Offline Demo Mode**, which is enabled by default.
* **Bulk Simulator:** Tab 4 accepts one CSV or JSONL file at a time (up to 500 records) or loads either bundled dataset from `Dataset/`. The required field is `message_text`; optional fields are `case_id`, `channel`, `recipient_count`, and `is_ai_drafted`. Expected evaluation-label fields are ignored.

---

## 5. Step-by-Step Blazor Application Setup

### Step 1: Open the Existing Project
Clone or download this repository, then open `src/WealthSupervisionDemo/WealthSupervisionDemo.slnx` in Visual Studio, or navigate to `src/WealthSupervisionDemo` in a terminal. The project already contains the application code; you do not need to scaffold a new Blazor app.

### Step 2: Restore NuGet Packages
From the project directory, restore the package versions specified in `WealthSupervisionDemo.csproj`:

```bash
dotnet restore
```

The project references `Azure.AI.Projects`, `Azure.Identity`, `Microsoft.Agents.AI.Foundry`, `Microsoft.Agents.AI.Workflows`, and `OpenTelemetry.Api`. `Azure.AI.Projects` provides the agent administration client used for named-agent setup.

### Step 3: Review the Project Files

```text
WealthSupervisionDemo/
├── appsettings.json
├── Program.cs
├── WealthSupervisionDemo.csproj
├── Dataset/
├── Models/
│   └── SupervisionModels.cs
├── Services/
│   ├── BulkMessageFileParser.cs
│   ├── FoundryAgentSetupService.cs
│   └── SupervisionOrchestratorService.cs
├── Components/
│   ├── App.razor
│   ├── Routes.razor
│   ├── _Imports.razor
│   ├── Layout/
│   └── Pages/
│       └── Home.razor
└── wwwroot/
    └── app.css
```

`FoundryAgentSetupService` defines the agent instructions and model assignments, checks for named Foundry agents, and creates missing ones. `SupervisionOrchestratorService` coordinates the simulated and live pipelines. `Home.razor` provides the three execution modes and four simulator views; `BulkMessageFileParser` and `Dataset` support bulk input.

### Step 4: Configure Services and Foundry Access
Both services are already registered in `Program.cs`:

```csharp
builder.Services.AddSingleton<FoundryAgentSetupService>();
builder.Services.AddSingleton<SupervisionOrchestratorService>();
```

The singleton orchestrator keeps the principal queue and demo audit records in memory while the app process is running; they are not durable storage. For either live mode, configure the Foundry project endpoint and model deployment names, and authenticate as described in [Section 6](#6-configuring-live-microsoft-foundry-vs-offline-demo-mode). Named-agent setup also requires permission to read and create agents in the project. Offline mode does not require Azure connectivity.

### Step 5: Build and Run Locally
In Visual Studio, run the project, or use these commands from the project directory:

```bash
dotnet build
dotnet run
```

Open the local URL displayed in the terminal. Select one execution mode in the header:

1. **OFFLINE DEMO MODE (Wi-Fi Safe):** Run the local simulation.
2. **LIVE MICROSOFT FOUNDRY:** Use the Foundry model deployments with application-defined instructions.
3. **LIVE AGENTS ON FOUNDRY:** When selected, the app checks the configured project and creates missing named agents before processing messages. Existing agents are reused without updating their instructions or models. Wait for setup to finish, then submit a synthetic message and review the agents in the Foundry portal. If setup fails, the app displays an error and retains the previous mode.

The selected mode applies to both the individual and bulk simulators. See [Section 6](#6-configuring-live-microsoft-foundry-vs-offline-demo-mode) for configuration and execution-mode details.

---

## 6. Configuring Live Microsoft Foundry vs. Offline Demo Mode

This application is engineered to be **100% immune to conference Wi-Fi failures** while supporting real Azure Foundry inference when connected.

### `appsettings.json` Configuration
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Foundry": {
    "ProjectEndpoint": "https://YOUR-FOUNDRY-RESOURCE.services.ai.azure.com/api/projects/YOUR-PROJECT",
    "ApiKey": "",
    "UseMockMode": true
  }
}
```

### Execution modes
Select exactly one mode in the header; the selection applies to both the individual and bulk simulators. `UseMockMode` chooses the initial mode (`true` for offline, `false` for direct Foundry model calls).

* **OFFLINE DEMO MODE (Wi-Fi Safe):** Executes the deterministic simulation without contacting Azure.
* **LIVE MICROSOFT FOUNDRY:** Sends requests to Foundry model deployments using agent instructions defined in the application. This does not create named Foundry agents.
* **LIVE AGENTS ON FOUNDRY:** On selection, a separate setup check looks for `GovernanceSentinelAgent`, `CommunicationClassifier`, `ContentStandardsReviewer`, `OffChannelSentinel`, `PreApprovalRouter`, and `RecordsKeeper` in the configured project. It creates only missing prompt agents, then uses the existing Foundry-managed definitions. The .NET app still orchestrates the workflow. The selection waits for setup to succeed; a failure is displayed and the previous mode remains selected. Existing agent instructions and model assignments are not updated; review them in Foundry before use. Setup is serialized within one app instance; avoid simultaneous first-time setup from multiple app instances against the same project.

For either live mode, set the project endpoint, leave `Foundry:ApiKey` empty, and sign in with `az login` locally or use an authorized managed identity. API-key authentication is not supported. The named-agent mode creates project resources when selected and can incur model usage costs when messages run. Role assignments may take time to propagate.

The demo does not implement Purview holds or durable WORM storage; an agent response claiming archival does not establish that it occurred.

### Bulk Simulator (Tab 4)
Load either bundled 500-message dataset or upload a single `.csv` or `.jsonl` file with up to 500 records. Messages run sequentially through the same six-agent orchestration used by the single-message simulator. Progress and per-message dispositions are shown, with expandable agent traces; records that fail are reported individually. CSV files must have a header row. JSONL files must contain one JSON object per line. Both formats require `message_text`; `case_id`, `channel`, `recipient_count`, and `is_ai_drafted` are optional. Expected evaluation labels are ignored. Missing channel, recipient count, and AI-drafted fields default to `Outlook`, `1`, and `true`.

### Strict Firm WSP Toggle
The top header also includes a **Strict WSP Mode** switch (`RequirePreSendPrincipalApprovalForAll`):
* **Standard FINRA 2210/3110 Mode (Default):** Retail communications (`> 25` recipients or Copilot Studio) and any flagged/low-confidence items are held pre-send for Principal approval (`HELD_FOR_PRINCIPAL_APPROVAL`). Clean 1-to-1 correspondence is logged to the Principal's FINRA 3110 post-use surveillance queue (`LOGGED_FOR_PRINCIPAL_SURVEILLANCE`)—**never marked agent-approved**.
* **Strict WSP () Mode (100% Pre-Send Principal Approval):** Holds **100% of communications** across all channels in draft state until a Registered Principal clicks Approve in Teams.

---

## 7. Understanding the Demo Scenarios and Walkthrough

Follow this four-step sequence in order to grasp the core concepts of the demonstration and how they address the supervision and compliance requirements:

1. **Scenario 1 — Executive Hook (`Executive Hook: Promissory + WhatsApp`):**
   * Click Preset **1** in Tab 1 (450 retail recipients, Copilot-drafted, promising *"guaranteed 12% return"* and *"Text me on WhatsApp"*).
   * Click **Send / Submit to Supervision Pipeline**.
   * Highlight how **Agent 1A** verifies identity, **Agents 2, 3, and 4** run concurrently, **Agent 1B** enforces Zero Agent Approval Authority, and **Agent 5** locks the draft in `HELD_FOR_PRINCIPAL_APPROVAL`.
2. **Human-in-the-Loop Principal Sign-Off (Tab 2):**
   * Click **Open in Principal Queue ->** to switch to Tab 2.
   * Show the 3-bullet Teams Adaptive Card summary generated by Agent 5. Demonstrate how a Registered Principal can **Edit** the draft directly or click **Reject Draft** with audit notes.
3. **False-Positive Suppression & Fail-Closed Safety (Presets 2 & 3):**
   * Return to Tab 1 and run **Preset 2 (`Benign "Guarantee"`)** to show how Agent 3 suppresses legacy lexicon false positives (*"I guarantee I'll send the PDF"*), routing to `LOGGED_FOR_PRINCIPAL_SURVEILLANCE` (saving ~$12M/yr in wasted principal review).
   * Run **Preset 3 (`Low Confidence <85% Fail-Closed`)** to show Agent 1B automatically escalating ambiguous phrasing (`Confidence = 78% < 85%`) to a Registered Principal.
4. **Zero-Trust DLP & SEC 17a-4 Examiner Proof (Preset 4 & Tab 3):**
   * Run **Preset 4 (`DLP Leak`)** to show **Agent 1A** blocking an unmasked account number (`ACCT-88492014`) before specialist fan-out.
   * Open **Tab 3 (`SEC 17a-4 Examiner Audit Vault`)** to display the immutable WORM JSON lineage containing the original Copilot prompt, draft text, 6-agent rationales, and Principal sign-off.

---

## 8. Code-to-Architecture Traceability Matrix

Use this table during Panel Q&A to map any box on Slide 8 directly to its implementation in `SupervisionOrchestratorService.cs`:

| Slide 8 Diagram Component | C# Class / Method / Variable | Behavior Enforced |
| :--- | :--- | :--- |
| **M365 Ingress & Entra Agent ID** | `AdvisorCommunicationEvent` (`Channel`, `EntraAgentId`, `HasCopilotProvenance`) | Captures channel origin, agent identity, recipient count, and AI-drafted metadata. |
| **Agent 1A: Governance Sentinel (Intake)** | `governanceSentinel.RunAsync(...)` & `hasAccountNumber` regex/DLP gate | Validates `EntraAgentId` and terminates external egress (`BLOCKED_DLP`) if account numbers or SSNs appear. |
| **Agents 2, 3 & 4: Concurrent Fan-Out** | `AgentWorkflowBuilder.BuildConcurrent(agents: [classifierAgent, contentReviewer, offChannelSentinel])` | Executes FINRA 2210 classification, content review, and FINRA 3110 off-channel checks in parallel. |
| **Agent 1B: Policy Gate & Fail-Closed** | `lowConfidenceFailClosed` (`minConfidence < 0.85`) & `requiresPreSendPrincipal` | Escalates low-confidence verdicts to human review and enforces **Zero Agent Approval Authority**. |
| **Agent 5: Pre-Approval Router (HITL)** | `preApprovalRouter.RunAsync(...)` & `ResolvePrincipalReview(...)` | Generates 3-bullet Teams brief and holds draft until a Registered Principal executes Approve, Edit & Approve, or Reject. |
| **FINRA 3110 Surveillance Queue** | `finalDisposition = "LOGGED_FOR_PRINCIPAL_SURVEILLANCE"` | Routes clean 1-to-1 correspondence to post-use Principal surveillance without ever marking it agent-approved. |
| **Agent 6: Records Keeper (17a-4)** | `recordsKeeper.RunAsync(...)` & `BuildAuditRecord(...)` | Writes immutable WORM JSON audit record with prompt, draft, rationales, and Principal decision on 100% of paths. |

