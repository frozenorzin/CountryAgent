using Country_Agent.Configuration;
using Country_Agent.Models;
using Country_Agent.Validation;
using Microsoft.Extensions.Options;

namespace Country_Agent.Security;

public sealed class AuthorityVerifier(IOptions<AgentOptions> options)
{
    public AuthorityCheck Verify(PipelineContext context, AgentDecision decision, int requestedMaxResults)
    {
        if (!context.Scopes.Contains("agent:execute"))
            return Deny("CALLER_SCOPE_DENIED", "Caller is not authorized to execute agent actions.");

        if (string.IsNullOrWhiteSpace(decision.Action))
            return Deny("ACTION_NOT_ALLOWED", "The model did not return an allowed action.");

        var action = decision.Action.Trim().ToUpperInvariant();
        if (!options.Value.Authority.AllowedActions.Contains(action, StringComparer.OrdinalIgnoreCase))
            return Deny("ACTION_NOT_ALLOWED", $"Action '{action}' is not in the configured allowlist.");

        if (!double.IsFinite(decision.Confidence)
            || decision.Confidence < options.Value.Authority.MinConfidence
            || decision.Confidence > 1.0)
        {
            return Deny("CONFIDENCE_TOO_LOW", "The decision did not meet the configured confidence threshold.");
        }

        var maximum = Math.Min(AgentRequestValidator.MaxAllowedResults, requestedMaxResults);
        var decisionLimit = decision.MaxResults is > 0 ? decision.MaxResults.Value : maximum;
        var effectiveMaxResults = Math.Min(decisionLimit, maximum);

        return new AuthorityCheck(true, "ALLOWED", "Action is allowed.", action, effectiveMaxResults);
    }

    private static AuthorityCheck Deny(string code, string reason) =>
        new(false, code, reason, "NONE", 0);
}

public sealed record AuthorityCheck(
    bool Allowed,
    string Code,
    string Reason,
    string ResolvedAction,
    int EffectiveMaxResults);
