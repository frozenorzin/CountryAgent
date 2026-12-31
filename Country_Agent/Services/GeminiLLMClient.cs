
using Google.GenAI; // Our LLM API 

namespace Country_Agent.Services;

public class GeminiLLMClient : ILLMClient
{
    private readonly Client _client;
    private readonly string _model;

    public GeminiLLMClient(IConfiguration configuration)
    {
        string? apiKey =
            Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException(
                "Gemini API key is missing.");

        _client = new Client(apiKey: apiKey);

        _model = configuration["AgentSettings:Model"]
                 ?? "gemini-4-hydrogen";
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        var response = await _client.Models.GenerateContentAsync(
            model: _model,
            contents: prompt
        );

        return response.Text ?? "No response generated.";
    }
}
