using Country_Agent.Models;
using Country_Agent.Security;
using Microsoft.Extensions.Caching.Memory;

namespace Country_Agent.Services;

public sealed class AgentOrchestrator(
    ILLMClient llmClient,
    AuthorityVerifier authorityVerifier,
    ICountryRepository countryRepository,
    IMemoryCache cache)
{
    public async Task<object> ExecuteAsync(
        PipelineContext context,
        string normalizedPrompt,
        int maxResults,
        CancellationToken ct)
    {
        var cacheKey = $"route:{normalizedPrompt}:{maxResults}";
        if (!cache.TryGetValue(cacheKey, out AgentDecision? decision) || decision is null)
        {
            decision = await llmClient.DecideAsync(context, normalizedPrompt, maxResults, ct);
            cache.Set(cacheKey, decision, TimeSpan.FromMinutes(2));
        }

        var authority = authorityVerifier.Verify(context, decision, maxResults);
        if (!authority.Allowed)
        {
            return new
            {
                context.CorrelationId,
                Boundary = "Boundary3_Denied",
                authority.Code,
                authority.Reason,
                decision.Confidence
            };
        }

        var countries = authority.ResolvedAction switch
        {
            "RECOMMEND_COUNTRIES" => await countryRepository.RecommendAsync(normalizedPrompt, authority.EffectiveMaxResults, ct),
            "GET_COUNTRIES" => await countryRepository.SearchAsync(null, authority.EffectiveMaxResults, ct),
            _ => throw new InvalidOperationException("Authority verifier returned an unsupported action.")
        };

        return new
        {
            context.CorrelationId,
            Boundary = "Boundary5_Allowed",
            Action = authority.ResolvedAction,
            decision.Confidence,
            decision.Rationale,
            Countries = countries
        };
    }
}