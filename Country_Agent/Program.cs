using Country_Agent.Services;
using Country_Agent.Data;
using Country_Agent.Models;
using Country_Agent.Configuration;
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure Agent settings from appsettings.json
builder.Services.Configure<AgentConfiguration_sample>(builder.Configuration.GetSection("Agent"));

// Register LLM client and Orchestrator
builder.Services.AddScoped<ILLMClient, GeminiLLMClient>();
builder.Services.AddScoped<AgentOrchestrator>();


// sample registries 
// builder.Services.AddScoped<ICountryTool, CountryTool>();
// builder.Services.AddScoped<IFlightSearchTool, FlightSearchTool>();
// builder.Services.AddScoped<ISearchTravelInfoTool, SearchTravelInfoTool>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/test-llm", async (ILLMClient llm) =>
{
    string result = await llm.GenerateResponseAsync(
        "Introduce yourself as a country recommendation AI Agent, with 5 Lines of response"
    );
    return Results.Ok(new { response = result });
});

app.MapGet("/countries", () =>
{
    return Results.Ok(CountryData.SampleData);
});

app.MapPost("/agent/query", async (AgentRequest request, AgentOrchestrator orchestrator) =>
{
    if (string.IsNullOrWhiteSpace(request.Prompt))
    {
        return Results.BadRequest(new { error = "Prompt cannot be empty." });
    }

    var result = await orchestrator.ProcessRequestAsync(request.Prompt);
    return Results.Ok(result);
});

// return the current Agent configuration
app.MapGet("/agent/config", (IOptions<AgentConfiguration_sample> options) =>
{
    var config = options.Value;
    return Results.Ok(config);
});

// testing the orchestrator on how user request is thought processed 
app.MapPost("/agent/orchestrator", (
    AgentRequest request,
    IOptions<AgentConfiguration_sample> options) =>
{
    // STEP 1: Read configuration
    var config = options.Value;

    // STEP 2: Initialize runtime context
    var runtimeInfo = new
    {
        AgentId = config.AgentId,
        AgentName = config.AgentName,
        MaxIterations = config.RuntimeSettings.MaxIterations,
        Timeout = config.RuntimeSettings.TimeOutSeconds,
        ExecutionMode = "Sequential"
    };

    // STEP 3: Create dummy memory updates
    var memoryInfo = new List<string>();

    memoryInfo.Add("test_orchestration");

    // STEP 4: Return execution result
    return Results.Ok(new
    {
        Status = "Orchestration_Completed",

        User_Request = request.Prompt,

        New_Runtime_Info = runtimeInfo,

        New_Memory_Info = memoryInfo,

        Execution_Sequence = new[]
        {
            "Configuration_Read",
            "Runtime_Initialized",
            "Memory_Updated",
            "Execution_Completed"
        }
    });
});

app.MapControllers();

app.Run();