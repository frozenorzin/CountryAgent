using System.Text.Json;
using Country_Agent.Configuration;
using Country_Agent.Data;
using Country_Agent.Models;

namespace Country_Agent.Services;

public class AgentOrchestrator
{
    private readonly ILLMClient _llmClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AgentOrchestrator(ILLMClient llmClient)
    {
        _llmClient = llmClient;
    }

    public async Task<object> ProcessRequestAsync(string userPrompt)
    {
        // 1. Build policy prompt and call LLM
        string policyPrompt = AgentInstructions.BuildPolicyPrompt(userPrompt);
        string rawResponse = await _llmClient.GenerateResponseAsync(policyPrompt);

        // 2. Clean up accidental markdown fences if Gemini adds them
        string cleanedJson = rawResponse
            .Replace("```json", "", StringComparison.OrdinalIgnoreCase)
            .Replace("```", "")
            .Trim();

        // 3. Deserialize LLM decision
        AgentDecision? decision;
        try
        {
            decision = JsonSerializer.Deserialize<AgentDecision>(cleanedJson, JsonOptions);
        }
        catch (JsonException)
        {
            return new
            {
                status = "DENY",
                error = "Failed to parse LLM decision.",
                rawResponse
            };
        }

        if (decision is null)
        {
            return new { status = "DENY", error = "Empty decision from LLM." };
        }

        // 4. Enforce policy threshold in C#
        if (!string.Equals(decision.Status, "ALLOW", StringComparison.OrdinalIgnoreCase) ||
            decision.Confidence < AgentInstructions.ConfidenceThreshold)
        {
            return new
            {
                status = "DENY",
                confidence = decision.Confidence,
                plan = decision.Plan,
                reason = "Request did not meet the 90% policy threshold."
            };
        }

        // 5. Trigger the approved task
        return decision.Action.ToUpperInvariant() switch
        {
            "GET_COUNTRIES" => new
            {
                status = "ALLOW",
                confidence = decision.Confidence,
                action = decision.Action,
                plan = decision.Plan,
                data = CountryData.SampleData
            },
            _ => new
            {
                status = "DENY",
                reason = $"Action '{decision.Action}' is not implemented."
            }
        };
    }
}