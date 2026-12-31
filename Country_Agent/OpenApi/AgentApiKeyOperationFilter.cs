using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Country_Agent.OpenApi;

public sealed class AgentApiKeyOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var route = context.ApiDescription.RelativePath;
        if (route is null || !route.StartsWith("agent/", StringComparison.OrdinalIgnoreCase))
            return;

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("AgentApiKey", context.Document)] = []
        });

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Missing or invalid agent API key." });
    }
}
