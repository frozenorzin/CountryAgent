namespace Country_Agent.Models;

public sealed class BoundaryCheckRequest
{
    public string Prompt { get; set; } = "";
    public string Action { get; set; } = "RECOMMEND_COUNTRIES";
    public double Confidence { get; set; } = 0.95;
    public int? MaxResults { get; set; } = 3;
}
