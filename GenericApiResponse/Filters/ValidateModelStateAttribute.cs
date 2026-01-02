using GenericApiResponse.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GenericApiResponse.Filters
{
    /// <summary>
    /// An action filter that automatically validates the model state and returns a standardized 
    /// <see cref="GenericApiResponse.Models.ApiResponse{T}"/> with validation errors if the state is invalid.
    /// </summary>
    public class ValidateModelStateAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Executed before the action starts. Checks if the model state is valid.
        /// </summary>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var validationProblem = new ValidationProblemDetails(context.ModelState);
                var traceId = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
                
                var response = ProblemDetailsMapper.FromValidationProblemDetails<object>(validationProblem, traceId);
                
                context.Result = new ObjectResult(response)
                {
                    StatusCode = 400
                };
            }
        }
    }
}
