using GenericApiResponse.Models;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GenericApiResponse.Extensions
{
    /// <summary>
    /// A Swagger schema filter that simplifies the representation of <see cref="ApiResponse{T}"/> and <see cref="PagedResponse{T}"/> 
    /// in the OpenAPI documentation. It ensures that the actual data type is correctly represented.
    /// </summary>
    public class GenericApiResponseSchemaFilter : ISchemaFilter
    {
        /// <summary>
        /// Applies the filter to the schema.
        /// </summary>
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type.IsGenericType && 
                (context.Type.GetGenericTypeDefinition() == typeof(ApiResponse<>) || 
                 context.Type.GetGenericTypeDefinition() == typeof(PagedResponse<>)))
            {
                // This is where you could customize how the generic response looks in Swagger.
                // By default, Swashbuckle does a good job, but sometimes developers want to hide
                // certain internal properties or change descriptions.
                
                schema.Description ??= $"A standardized API response wrapping {context.Type.GetGenericArguments()[0].Name}.";
            }
        }
    }
}
