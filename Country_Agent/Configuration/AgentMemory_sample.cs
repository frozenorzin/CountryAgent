namespace Country_Agent.Configuration
{
    public class AgentMemory_sample 
    {
        /// <summary>
        /// Stores previous history to identify the user and maintain personalized memory for each user.
        /// </summary>
        public string UserId { get; set; }
        public string[] TravelPreferences { get; set; }

        public string LastRecommendation { get; set; }
        public DateTime LastUpdatedAt { get; set; }


    }
}
