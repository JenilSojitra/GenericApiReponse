using GenericApiResponse.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using System.Diagnostics;

namespace GenericApiResponse.Middleware
{
    /// <summary>
    /// Middleware that globally handles unhandled exceptions in the ASP.NET Core pipeline.
    /// Converts all exceptions into a standardized <see cref="ApiResponse{T}"/> format for consistent API responses.
    /// </summary>
    internal class ApiResponseExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiResponseExceptionMiddleware> _logger;
        private readonly ApiResponseExceptionOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiResponseExceptionMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next <see cref="RequestDelegate"/> in the pipeline.</param>
        /// <param name="logger">The logger instance.</param>
        /// <param name="options">The configuration options for exception handling.</param>
        public ApiResponseExceptionMiddleware(
            RequestDelegate next, 
            ILogger<ApiResponseExceptionMiddleware> logger,
            ApiResponseExceptionOptions options)
        {
            _next = next;
            _logger = logger;
            _options = options;
        }

        /// <summary>
        /// Invokes the middleware for each HTTP request.
        /// </summary>
        /// <param name="httpContext">The current HTTP context.</param>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            
            _logger.LogError(ex, "An unhandled exception occurred. TraceId: {TraceId}", traceId);

            var statusCode = HttpStatusCode.InternalServerError;
            var message = "Internal server error";
            var errorCode = "INTERNAL_ERROR";

            // Check for custom mappings
            if (_options.TryGetMapping(ex.GetType(), out var mapping) && mapping != null)
            {
                var result = mapping(ex);
                statusCode = result.StatusCode;
                message = result.Message;
                errorCode = result.ErrorCode ?? errorCode;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            IDictionary<string, object?>? meta = null;
            if (_options.IncludeStackTrace)
            {
                meta = new Dictionary<string, object?>
                {
                    ["stackTrace"] = ex.StackTrace,
                    ["exceptionType"] = ex.GetType().Name
                };
            }

            var apiError = new ApiError(ex.Message, code: errorCode, meta: meta);
            var response = ApiResponse<object>.Fail(apiError, message, (int)statusCode, traceId);

            var json = JsonSerializer.Serialize(
                response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
            );

            await context.Response.WriteAsync(json);
        }
    }
}