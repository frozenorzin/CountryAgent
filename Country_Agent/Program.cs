using Country_Agent.Configuration;
using Country_Agent.Endpoints;
using Country_Agent.OpenApi;
using Country_Agent.Security;
using Country_Agent.Services;
using Country_Agent.Validation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Country Agent API",
        Version = "v1",
        Description = "Country data, recommendations, agent orchestration, and boundary diagnostics."
    });
    options.AddSecurityDefinition("AgentApiKey", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = AgentApiKeyAuthenticationHandler.HeaderName,
        Description = "Development uses the local sample key. Configure a private key for non-development environments."
    });
    options.OperationFilter<AgentApiKeyOperationFilter>();
    options.OrderActionsBy(description => description.RelativePath);
});

builder.Services.AddOptions<AgentOptions>()
    .Bind(builder.Configuration.GetSection(AgentOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddAuthentication(AgentApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, AgentApiKeyAuthenticationHandler>(
        AgentApiKeyAuthenticationHandler.SchemeName,
        _ => { });
builder.Services.AddAuthorization();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<ILLMClient, GeminiLLMClient>();
builder.Services.AddScoped<ICountryRepository, CsvCountryRepository>();
builder.Services.AddScoped<AuthorityVerifier>();
builder.Services.AddScoped<AgentOrchestrator>();
builder.Services.AddSingleton<AgentRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Country Agent API v1");
        options.DocumentTitle = "Country Agent API";
        options.DisplayOperationId();
        options.EnableFilter();
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapCountryEndpoints();
app.MapAgentEndpoints();

app.Run();