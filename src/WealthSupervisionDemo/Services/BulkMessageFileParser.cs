// Author: Faisal Mustafa
using System.Globalization;
using System.Text.Json;
using Microsoft.VisualBasic.FileIO;
using WealthSupervisionDemo.Models;

namespace WealthSupervisionDemo.Services;

public sealed record BulkMessageInput(string CaseId, AdvisorCommunicationEvent Communication);

public static class BulkMessageFileParser
{
    public const int MaximumMessages = 500;

    public static List<BulkMessageInput> ParseCsv(Stream stream)
    {
        using var reader = new StreamReader(stream, leaveOpen: true);
        using var parser = new TextFieldParser(reader)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");

        string[]? headers = parser.ReadFields();
        if (headers is null)
        {
            throw new InvalidDataException("The CSV file is empty.");
        }

        var headerIndexes = headers
            .Select((header, index) => new { Name = header.Trim(), Index = index })
            .ToDictionary(item => item.Name, item => item.Index, StringComparer.OrdinalIgnoreCase);
        if (!headerIndexes.ContainsKey("message_text"))
        {
            throw new InvalidDataException("The CSV must include a 'message_text' column.");
        }

        var messages = new List<BulkMessageInput>();
        while (!parser.EndOfData)
        {
            string[]? fields = parser.ReadFields();
            if (fields is null || fields.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            EnsureCapacity(messages.Count + 1);
            string caseId = GetField(fields, headerIndexes, "case_id");
            caseId = string.IsNullOrWhiteSpace(caseId) ? $"row-{messages.Count + 1}" : caseId;
            string messageText = GetField(fields, headerIndexes, "message_text");
            messages.Add(CreateInput(
                caseId,
                messageText,
                GetField(fields, headerIndexes, "channel"),
                GetField(fields, headerIndexes, "recipient_count"),
                GetField(fields, headerIndexes, "is_ai_drafted"),
                messages.Count + 1));
        }

        ValidateNotEmpty(messages.Count);
        return messages;
    }

    public static List<BulkMessageInput> ParseJsonLines(Stream stream)
    {
        using var reader = new StreamReader(stream, leaveOpen: true);
        var messages = new List<BulkMessageInput>();
        string? line;
        var lineNumber = 0;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            EnsureCapacity(messages.Count + 1);
            using JsonDocument document = ParseJsonDocument(line, lineNumber);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException($"JSONL line {lineNumber} must contain a JSON object.");
            }

            JsonElement root = document.RootElement;
            string caseId = GetJsonString(root, "case_id");
            caseId = string.IsNullOrWhiteSpace(caseId) ? $"row-{messages.Count + 1}" : caseId;
            messages.Add(CreateInput(
                caseId,
                GetJsonString(root, "message_text"),
                GetJsonString(root, "channel"),
                GetJsonScalar(root, "recipient_count"),
                GetJsonScalar(root, "is_ai_drafted"),
                messages.Count + 1));
        }

        ValidateNotEmpty(messages.Count);
        return messages;
    }

    private static BulkMessageInput CreateInput(
        string caseId,
        string messageText,
        string channel,
        string recipientCount,
        string isAiDrafted,
        int recordNumber)
    {
        if (string.IsNullOrWhiteSpace(messageText))
        {
            throw new InvalidDataException($"Record {recordNumber} has an empty 'message_text'.");
        }

        int recipients = 1;
        if (!string.IsNullOrWhiteSpace(recipientCount) &&
            (!int.TryParse(recipientCount, NumberStyles.Integer, CultureInfo.InvariantCulture, out recipients) || recipients < 0))
        {
            throw new InvalidDataException($"Record {recordNumber} has an invalid 'recipient_count'; use a non-negative integer.");
        }

        bool aiDrafted = true;
        if (!string.IsNullOrWhiteSpace(isAiDrafted) && !bool.TryParse(isAiDrafted, out aiDrafted))
        {
            throw new InvalidDataException($"Record {recordNumber} has an invalid 'is_ai_drafted'; use true or false.");
        }

        var message = new AdvisorCommunicationEvent
        {
            MessageId = $"BULK-{Guid.NewGuid():N}",
            AdvisorName = "Bulk Simulator Dataset",
            Channel = string.IsNullOrWhiteSpace(channel) ? "Outlook" : channel.Trim(),
            RetailRecipientCount = recipients,
            HasCopilotProvenance = aiDrafted,
            DraftContent = messageText.Trim()
        };

        return new BulkMessageInput(caseId, message);
    }

    private static string GetField(string[] fields, IReadOnlyDictionary<string, int> headerIndexes, string name)
    {
        if (!headerIndexes.TryGetValue(name, out int index) || index >= fields.Length)
        {
            return string.Empty;
        }

        return fields[index];
    }

    private static JsonDocument ParseJsonDocument(string line, int lineNumber)
    {
        try
        {
            return JsonDocument.Parse(line);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"JSONL line {lineNumber} is invalid: {ex.Message}", ex);
        }
    }

    private static string GetJsonString(JsonElement root, string name)
    {
        if (!TryGetJsonProperty(root, name, out JsonElement value) || value.ValueKind == JsonValueKind.Null)
        {
            return string.Empty;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw new InvalidDataException($"JSONL property '{name}' must be a string.");
        }

        return value.GetString() ?? string.Empty;
    }

    private static string GetJsonScalar(JsonElement root, string name)
    {
        if (!TryGetJsonProperty(root, name, out JsonElement value) || value.ValueKind == JsonValueKind.Null)
        {
            return string.Empty;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? string.Empty,
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => value.ToString(),
            _ => throw new InvalidDataException($"JSONL property '{name}' must be a scalar value.")
        };
    }

    private static bool TryGetJsonProperty(JsonElement root, string name, out JsonElement value)
    {
        foreach (JsonProperty property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static void EnsureCapacity(int count)
    {
        if (count > MaximumMessages)
        {
            throw new InvalidDataException($"The file exceeds the maximum of {MaximumMessages} messages.");
        }
    }

    private static void ValidateNotEmpty(int count)
    {
        if (count == 0)
        {
            throw new InvalidDataException("The file contains no messages to process.");
        }
    }
}
