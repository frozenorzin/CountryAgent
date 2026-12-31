using System.ComponentModel.DataAnnotations;

namespace Country_Agent.Configuration;

public sealed class AgentOptions
{
    public const string SectionName = "Agent";

    [Required]
    public ModelSettingsOptions ModelSettings { get; init; } = new();

    [Required]
    public AuthorityOptions Authority { get; init; } = new();

    [Required]
    public TimeoutOptions Timeouts { get; init; } = new();
}

public sealed class ModelSettingsOptions
{
    [Required, MinLength(1)]
    public string ModelName { get; init; } = "gemini-2.5-flash";

    [Range(0.0, 2.0)]
    public double Temperature { get; init; } = 0.2;

    [Required, Url]
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta";
}

public sealed class AuthorityOptions
{
    [Range(0.0, 1.0)]
    public double MinConfidence { get; init; } = 0.90;

    public string[] AllowedActions { get; init; } = ["GET_COUNTRIES", "RECOMMEND_COUNTRIES"];

    [Range(1, 10)]
    public int MaxToolsPerRequest { get; init; } = 1;

    public bool AllowOsTasks { get; init; } = false;
}

public sealed class TimeoutOptions
{
    [Range(1, 120)]
    public int LlmSeconds { get; init; } = 120;

    [Range(1, 60)]
    public int AdapterSeconds { get; init; } = 5;
}