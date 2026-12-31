namespace Country_Agent.Models
{
    public class AgentDecision
    {
        public string Status { get; set; } = "DENY";
        public double Confidence { get; set; }
        public string Action { get; set; } = "NONE";
        public string Plan { get; set; } = string.Empty;
     }
   
}

