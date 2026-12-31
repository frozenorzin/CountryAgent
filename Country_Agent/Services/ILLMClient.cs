using Country_Agent.Models;

namespace Country_Agent.Services;

public interface ILLMClient
{
    Task<AgentDecision> DecideAsync(
        PipelineContext context,
        string normalizedPrompt,
        int maxResults,
        CancellationToken ct);
}
