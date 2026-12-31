namespace Country_Agent.Models
{
    public class CountrySuggestionResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public Country? SuggestedCountry { get; set; }

        public string AgentResponse { get; set; } = "";
    }
}
