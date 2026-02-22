using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QuVian.SharedLibrary.Extensions.Swagger;

/// <summary>
/// Ensures GUID parameters are displayed as UUIDs in Swagger UI.
/// </summary>
public class GuidParameterFilter : IParameterFilter
{
    /// <inheritdoc />
    public void Apply(OpenApiParameter parameter, ParameterFilterContext context)
    {
        if (parameter.Schema.Type == "string" && context.ApiParameterDescription.Type == typeof(Guid))
        {
            parameter.Schema.Format = "uuid";
        }
    }
}