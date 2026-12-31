
namespace Country_Agent.Services;

public interface ILLMClient
{
    Task<string> GenerateResponseAsync(string prompt);
}
