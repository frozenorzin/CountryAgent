using System.Security.Claims;
using Country_Agent.Configuration;
using Country_Agent.Models;
using Country_Agent.Security;
using Country_Agent.Services;
using Country_Agent.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Country_Agent.Endpoints;

public static class AgentEndpoints
{
    public static IEndpointRouteBuilder MapAgentEndpoints(this IEndpointRouteBuilder app)
    {
        var agent = app.MapGroup("/agent").RequireAuthorization();

        agent.MapGet("/countries", async (
            string? search,
            int? limit,
            ICountryRepository repository,
            CancellationToken ct) =>
        {
            if (limit is <= 0 or > AgentRequestValidator.MaxAllowedResults)
                return Results.BadRequest(new { code = "MAX_RESULTS_INVALID", message = $"limit must be between 1 and {AgentRequestValidator.MaxAllowedResults}." });
            if (search?.Length > 100)
                return Results.BadRequest(new { code = "SEARCH_TOO_LONG", message = "search cannot exceed 100 characters." });

            var countries = await repository.SearchAsync(search, limit ?? AgentRequestValidator.MaxAllowedResults, ct);
            return Results.Ok(new { count = countries.Count, countries });
        })
        .WithTags("Agent - Country Tools")
        .WithSummary("Fetch supported countries")
        .WithDescription("API-key-protected country search against the current CSV catalog.");

        agent.MapPost("/recommend", async (
            [FromBody] AgentRequest request,
            AgentRequestValidator validator,
            ICountryRepository repository,
            CancellationToken ct) =>
        {
            var validation = validator.Validate(request.Prompt, request.MaxResults);
            if (!validation.IsValid)
                return InvalidRequest(validation);

            var countries = await repository.RecommendAsync(validation.NormalizedPrompt!, validation.MaxResults, ct);
            return Results.Ok(new { action = "RECOMMEND_COUNTRIES", count = countries.Count, countries });
        })
        .WithTags("Agent - Country Tools")
        .WithSummary("Recommend matching countries")
        .WithDescription("Ranks countries from the current CSV catalog using the supplied preferences. Does not require Gemini.");

        agent.MapPost("/query", HandleQueryAsync)
            .WithTags("Agent - Orchestration")
            .WithSummary("Run an agent query")
            .WithDescription("Uses Gemini to select an allowlisted country action, then executes it against the CSV catalog. Requires GEMINI_API_KEY.");
        agent.MapPost("/orchestrator", HandleQueryAsync)
            .WithTags("Agent - Orchestration")
            .WithSummary("Run the orchestration pipeline")
            .WithDescription("Alias for /agent/query; validates, routes, checks authority, and fetches country results.");

        agent.MapGet("/boundaries", () => Results.Ok(new
        {
            boundaries = new[]
            {
                new { id = "Boundary1", name = "Input validation", enforced = true, details = "Prompt length, control characters, blocked instructions, and maxResults are validated." },
                new { id = "Boundary2", name = "Agent access", enforced = true, details = $"All /agent routes require the {AgentApiKeyAuthenticationHandler.HeaderName} header." },
                new { id = "Boundary3", name = "Action authority", enforced = true, details = "Only configured country actions meeting the confidence threshold execute." },
                new { id = "Boundary4", name = "Result limit", enforced = true, details = $"Responses are capped at {AgentRequestValidator.MaxAllowedResults} countries." },
                new { id = "Boundary5", name = "Data grounding", enforced = true, details = "Country fetch and recommendation results come from Data/countries.csv." }
            }
        }))
        .WithTags("Agent - Guardrails")
        .WithSummary("List agent boundaries")
        .WithDescription("Describes the input, access, action, result-count, and data-grounding checks enforced by the API.");

        agent.MapPost("/boundary/check", (
            [FromBody] BoundaryCheckRequest request,
            AgentRequestValidator validator,
            AuthorityVerifier authorityVerifier,
            HttpContext httpContext) =>
        {
            var validation = validator.Validate(request.Prompt, request.MaxResults);
            if (!validation.IsValid)
                return InvalidRequest(validation);

            var decision = new AgentDecision
            {
                Action = request.Action,
                Confidence = request.Confidence,
                MaxResults = validation.MaxResults
            };
            var context = CreateContext(httpContext, "boundary-check");
            var authority = authorityVerifier.Verify(context, decision, validation.MaxResults);

            return Results.Ok(new
            {
                mode = "diagnostic-only; no country action is executed",
                context.CorrelationId,
                Boundary1 = new { passed = true, code = "INPUT_VALID" },
                Boundary2 = new { passed = true, caller = context.CallerId },
                Boundary3 = new { passed = authority.Allowed, authority.Code, authority.Reason },
                Boundary4 = new { passed = true, requested = request.MaxResults ?? AgentRequestValidator.DefaultMaxResults, effective = authority.EffectiveMaxResults },
                overallPassed = authority.Allowed
            });
        })
        .WithTags("Agent - Guardrails")
        .WithSummary("Check request and action boundaries")
        .WithDescription("Diagnostic only: validates the request and a supplied action/confidence pair. It does not execute any country action.");

        agent.MapGet("/config", (IOptions<AgentOptions> options) => Results.Ok(new
        {
            model = options.Value.ModelSettings.ModelName,
            allowedActions = options.Value.Authority.AllowedActions,
            minimumConfidence = options.Value.Authority.MinConfidence,
            maxResults = AgentRequestValidator.MaxAllowedResults
        }))
        .WithTags("Agent - Configuration")
        .WithSummary("Read safe agent configuration")
        .WithDescription("Returns non-secret model, allowlist, confidence, and result-limit settings.");

        return app;
    }

    private static async Task<IResult> HandleQueryAsync(
        [FromBody] AgentRequest request,
        [FromHeader(Name = "X-Correlation-Id")] string? correlationId,
        AgentRequestValidator validator,
        AgentOrchestrator orchestrator,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var validation = validator.Validate(request.Prompt, request.MaxResults);
        if (!validation.IsValid)
            return InvalidRequest(validation);

        var context = CreateContext(httpContext, correlationId);
        try
        {
            var result = await orchestrator.ExecuteAsync(context, validation.NormalizedPrompt!, validation.MaxResults, ct);
            return Results.Ok(result);
        }
        catch (AgentDependencyUnavailableException ex)
        {
            return Results.Problem(title: "Agent dependency unavailable", detail: ex.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return Results.Problem(
                title: "Agent model request timed out",
                detail: "Gemini did not respond before the configured Agent:Timeouts:LlmSeconds limit. Retry the request or increase that setting.",
                statusCode: StatusCodes.Status504GatewayTimeout);
        }
        catch (HttpRequestException ex)
        {
            return Results.Problem(title: "Agent model request failed", detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
        }
    }

    private static PipelineContext CreateContext(HttpContext httpContext, string? correlationId)
    {
        var scopes = httpContext.User.FindAll("scope")
            .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return new PipelineContext(
            string.IsNullOrWhiteSpace(correlationId) ? Guid.NewGuid().ToString("N") : correlationId.Trim(),
            httpContext.User.FindFirstValue(ClaimTypes.Name) ?? "unknown",
            scopes,
            DateTimeOffset.UtcNow);
    }

    private static IResult InvalidRequest(ValidationOutcome validation) => Results.Problem(
        title: "Request rejected at Boundary1",
        detail: validation.Message,
        statusCode: StatusCodes.Status400BadRequest,
        extensions: new Dictionary<string, object?> { ["code"] = validation.ErrorCode });
}