using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Country_Agent.Security;

public sealed class AgentApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration,
    IWebHostEnvironment environment)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "AgentApiKey";
    public const string HeaderName = "X-Agent-Api-Key";
    public const string DevelopmentSampleKey = "country-agent-sample-key";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var suppliedKey = Request.Headers.TryGetValue(HeaderName, out var suppliedValues)
            ? suppliedValues.ToString()
            : "";
        var isValid = KeysMatch(suppliedKey, configuration["Agent:Access:ApiKey"])
            || KeysMatch(suppliedKey, Environment.GetEnvironmentVariable("AGENT_API_KEY"))
            || (environment.IsDevelopment() && KeysMatch(suppliedKey, DevelopmentSampleKey));

        if (!isValid)
        {
            return Task.FromResult(AuthenticateResult.Fail("Agent API key is missing or invalid."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "country-agent-client"),
            new Claim(ClaimTypes.Name, "country-agent-client"),
            new Claim("scope", "agent:execute"),
            new Claim("scope", "countries:read"),
            new Claim("scope", "countries:recommend"),
            new Claim("scope", "boundaries:check")
        };
        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static bool KeysMatch(string supplied, string? expected)
    {
        if (string.IsNullOrWhiteSpace(expected))
            return false;

        var suppliedBytes = Encoding.UTF8.GetBytes(supplied);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);

        return suppliedBytes.Length == expectedBytes.Length
            && CryptographicOperations.FixedTimeEquals(suppliedBytes, expectedBytes);
    }
}
