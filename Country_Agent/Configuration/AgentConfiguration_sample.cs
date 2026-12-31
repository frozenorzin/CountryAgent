namespace Country_Agent.Configuration
{
    public class AgentConfiguration_sample
    
    {
        public string AgentId { get; set; } = "Agent_001";
        public string AgentName { get; set; } = "Country Agent";
        public AgentModel_sample ModelSettings { get; set; }
        public AgentMemory_sample MemorySettings { get; set; }
        public AgentInstructions_sample InstructionsSettings { get; set; }
        public AgentContext_sample ContextSettings { get; set; }
        public AgentRuntimeSettings_sample RuntimeSettings { get; set; }

        public ToolRegistry ToolRegistry { get; set; }
    }

    public class ToolRegistry
    {
        public bool EnableCountryDatabase { get; set; } = false;
        public bool EnableFlightSearchAPI { get; set; } = false;
        public bool EnableTravelSearchAPI { get; set; } = false;
    }
}
