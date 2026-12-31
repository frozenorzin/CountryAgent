using Country_Agent.Models;

namespace Country_Agent.Services;

public interface ICountryRepository
{
    Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct);
    Task<IReadOnlyList<Country>> SearchAsync(string? search, int maxResults, CancellationToken ct);
    Task<IReadOnlyList<Country>> RecommendAsync(string prompt, int maxResults, CancellationToken ct);
}
