using System.Net;

namespace GenericApiResponse.Middleware
{
    /// <summary>
    /// Options for configuring the <see cref="ApiResponseExceptionMiddleware"/>.
    /// </summary>
    public class ApiResponseExceptionOptions
    {
        private readonly Dictionary<Type, Func<Exception, (HttpStatusCode StatusCode, string Message, string? ErrorCode)>> _exceptionMappings = new();

        /// <summary>
        /// Maps an exception type to a specific HTTP status code, message, and error code.
        /// </summary>
        /// <typeparam name="TException">The type of exception to map.</typeparam>
        /// <param name="statusCode">The HTTP status code to return.</param>
        /// <param name="messageFunc">A function that returns a human-readable message based on the exception.</param>
        /// <param name="errorCode">An optional machine-readable error code.</param>
        public void Map<TException>(HttpStatusCode statusCode, Func<TException, string> messageFunc, string? errorCode = null)
            where TException : Exception
        {
            _exceptionMappings[typeof(TException)] = ex => (statusCode, messageFunc((TException)ex), errorCode);
        }

        /// <summary>
        /// Gets the mapping for a specific exception type.
        /// </summary>
        internal bool TryGetMapping(Type exceptionType, out Func<Exception, (HttpStatusCode StatusCode, string Message, string? ErrorCode)>? mapping)
        {
            return _exceptionMappings.TryGetValue(exceptionType, out mapping);
        }

        /// <summary>
        /// If true, includes structured stack trace information in the error response (Development only recommended).
        /// </summary>
        public bool IncludeStackTrace { get; set; } = false;
    }
}
