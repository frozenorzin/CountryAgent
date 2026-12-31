using Country_Agent.Services;
using Country_Agent.Validation;

namespace Country_Agent.Endpoints;

public static class CountryEndpoints
{
    public static IEndpointRouteBuilder MapCountryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/countries", async (
            string? search,
            int? limit,
            ICountryRepository repository,
            CancellationToken ct) =>
        {
            if (limit is <= 0 or > AgentRequestValidator.MaxAllowedResults)
                return Results.BadRequest(new { code = "MAX_RESULTS_INVALID", message = $"limit must be between 1 and {AgentRequestValidator.MaxAllowedResults}." });

            if (search?.Length > 100)
                return Results.BadRequest(new { code = "SEARCH_TOO_LONG", message = "search cannot exceed 100 characters." });

            var countries = await repository.SearchAsync(
                search,
                limit ?? AgentRequestValidator.MaxAllowedResults,
                ct);
            return Results.Ok(new { count = countries.Count, countries });
        })
        .WithTags("Countries")
        .WithSummary("Search the country catalog")
        .WithDescription("Returns country records from the current CSV catalog. This public route does not require the agent API key.");

        return app;
    }
}
