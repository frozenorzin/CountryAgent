namespace Country_Agent.Models;

public sealed class AgentRequest
{
    public string Prompt { get; set; } = "";
    public int? MaxResults { get; set; }
}
