namespace Country_Agent.Models;

public sealed record PipelineContext(
    string CorrelationId,
    string CallerId,
    IReadOnlySet<string> Scopes,
    DateTimeOffset ReceivedAtUtc);

public sealed record ValidationOutcome(
    bool IsValid,
    string? ErrorCode,
    string? Message,
    string? NormalizedPrompt,
    int MaxResults);