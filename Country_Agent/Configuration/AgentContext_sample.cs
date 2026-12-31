namespace Country_Agent.Configuration
{
    public class AgentContext_sample

    // context is the state of agent at given point of time, it can be used to store the user request, retrieved data from tools, and other relevant information that can help the agent to make better decisions and provide more relevant responses.
    {
        public string UserRequest { get; set; }
        public string AvailableCountries { get; set; } // data layer
        public string RetrievedTravelInfo { get; set; } // simple RAG
        public DateTime ContextTimestamp { get; set; }
    }
}
