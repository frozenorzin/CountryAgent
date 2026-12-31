namespace Country_Agent.Models;

public sealed class AgentDecision
{
    public string Action { get; init; } = "DENY";
    public double Confidence { get; init; }
    public string Rationale { get; init; } = "";
    public int? MaxResults { get; init; }
}