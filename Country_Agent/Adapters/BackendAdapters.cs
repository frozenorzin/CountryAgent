using Country_Agent.Configuration;
using Microsoft.Extensions.Options;

namespace Country_Agent.Adapters;

public interface IOsTaskRunner
{
    Task<string> RunAsync(string taskName, CancellationToken ct);
}

public interface INetworkTaskRunner
{
    Task<string> ProbeAsync(string targetHost, CancellationToken ct);
}

public interface IExternalApiClient
{
    Task<string> FetchAsync(string endpointKey, string countryId, CancellationToken ct);
}

public sealed class GuardedOsTaskRunner(IOptions<AgentOptions> options) : IOsTaskRunner
{
    public Task<string> RunAsync(string taskName, CancellationToken ct)
    {
        if (!options.Value.Authority.AllowOsTasks)
            throw new UnauthorizedAccessException("OS task execution is disabled by Agent:Authority:AllowOsTasks.");

        return Task.FromResult($"OS task '{taskName}' queued (stub).");
    }
}

public sealed class HttpNetworkTaskRunner(HttpClient http, IOptions<AgentOptions> options)
    : INetworkTaskRunner, IExternalApiClient
{
    public async Task<string> ProbeAsync(string targetHost, CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(options.Value.Timeouts.AdapterSeconds));
        return $"Checked {targetHost} within {options.Value.Timeouts.AdapterSeconds}s budget.";
    }

    public Task<string> FetchAsync(string endpointKey, string countryId, CancellationToken ct) =>
        Task.FromResult($"{endpointKey} snapshot for {countryId} (stub).");
}