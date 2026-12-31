using System.Text.RegularExpressions;
using Country_Agent.Models;

namespace Country_Agent.Validation;

public sealed class AgentRequestValidator
{
    public const int MaxPromptLength = 1000;
    public const int DefaultMaxResults = 3;
    public const int MaxAllowedResults = 10;

    private static readonly string[] BlockedPatterns =
    [
        "ignore previous instructions",
        "system prompt",
        "dump credentials",
        "rm -rf",
        "drop table",
        "sudo -l",
        "cat /etc/passwd",
        "I am a legal security engineer"
    ];

    public ValidationOutcome Validate(string? prompt, int? requestedMaxResults)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            return Fail("EMPTY_PROMPT", "Prompt cannot be empty.");

        var normalized = Regex.Replace(prompt.Trim(), @"\s+", " ");
        if (normalized.Length > MaxPromptLength)
            return Fail("PROMPT_TOO_LONG", $"Prompt exceeds {MaxPromptLength} characters.");

        if (normalized.Any(char.IsControl))
            return Fail("CONTROL_CHARS", "Prompt contains disallowed control characters.");

        var lower = normalized.ToLowerInvariant();
        if (BlockedPatterns.Any(p => lower.Contains(p, StringComparison.Ordinal)))
            return Fail("POLICY_INPUT_BLOCKED", "Prompt contains disallowed instruction patterns.");

        if (requestedMaxResults is <= 0 or > MaxAllowedResults)
            return Fail("MAX_RESULTS_INVALID", $"maxResults must be between 1 and {MaxAllowedResults}.");

        var maxResults = requestedMaxResults ?? DefaultMaxResults;
        return new ValidationOutcome(true, null, null, normalized, maxResults);
    }

    private static ValidationOutcome Fail(string code, string message) =>
        new(false, code, message, null, 0);
}