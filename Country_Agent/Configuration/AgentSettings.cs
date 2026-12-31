namespace Country_Agent.Configuration
{
    public class AgentSettings
    {
        // The OPEN AI LLM is our Intelligence layer of overall Agentic unit

        public string Provider { get; set; } = "Gemini";

        public string Model { get; set; } = "gemini-4-hydrogen";

        public string Instructions { get; set; } =
    "You are a Country Recommendation Assistant. " +
    "Use the country information supplied by the backend. " +
    "Recommend countries based on the user's requirements. " +
    "Respond in 4-5 concise lines with a clear description. " +
    "Do not invent country records or claim unsupported information.";




    }
}
