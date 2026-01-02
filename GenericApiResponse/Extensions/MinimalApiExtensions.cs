using GenericApiResponse.Models;
using Microsoft.AspNetCore.Http;

namespace GenericApiResponse.Extensions
{
    /// <summary>
    /// Provides extension methods for returning <see cref="ApiResponse{T}"/> as an <see cref="IResult"/>
    /// for use in ASP.NET Core Minimal APIs.
    /// </summary>
    public static class MinimalApiExtensions
    {
        /// <summary>
        /// Converts the <see cref="ApiResponse{T}"/> into an <see cref="IResult"/> with the appropriate HTTP status code.
        /// </summary>
        /// <typeparam name="T">The type of the data payload.</typeparam>
        /// <param name="response">The API response to convert.</param>
        /// <returns>An <see cref="IResult"/> that results in the standardized JSON response.</returns>
        public static IResult ToResult<T>(this ApiResponse<T> response)
        {
            return Results.Json(response, statusCode: response.Code ?? 200);
        }

        /// <summary>
        /// Converts the <see cref="PagedResponse{T}"/> into an <see cref="IResult"/> with the appropriate HTTP status code.
        /// </summary>
        /// <typeparam name="T">The type of items in the paged response.</typeparam>
        /// <param name="response">The paged API response to convert.</param>
        /// <returns>An <see cref="IResult"/> that results in the standardized JSON response.</returns>
        public static IResult ToResult<T>(this PagedResponse<T> response)
        {
            return Results.Json(response, statusCode: response.Code ?? 200);
        }
    }
}
