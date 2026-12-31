namespace Country_Agent.Configuration
{
    public class AgentModel_sample
    {

        // Stage 1 of the Agent, the LLM Model Configuration 

        public string Provider { get; set; }
        public string ModelName { get; set; } // example Gemini Hydrogen, GPT 6 Sol etc..
        public float Temperature { get; set; } // Variability of the model, 0.0 to 1.0

        public int MaxTokens { get; set; }

        public string APICredentials { get; set; }
    }
}
