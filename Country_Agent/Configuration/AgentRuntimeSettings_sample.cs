namespace Country_Agent.Configuration
{
    public class AgentRuntimeSettings_sample
    // shows agent runtime settings, which can be used to configure the agent's behavior and performance. It can include settings for the model, memory, context, and instructions.
    {
        public int MaxIterations { get; set; }
        public int TimeOutSeconds { get; set; }
        public bool EnableMemory { get; set; } = false;
        public bool EnableWebSearch { get; set; } = false;
        public bool ToolValidationNeeded { get; set; } = true;

        public bool EnableParallelTools { get; set; } = false;


    }
}
