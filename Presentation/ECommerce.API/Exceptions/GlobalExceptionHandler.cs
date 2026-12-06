using ECommerce.Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(e => e.ErrorMessage)
                              .Distinct()
                              .ToArray());

                var validationProblem = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed.",
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(
                    validationProblem,
                    options: null,
                    cancellationToken: cancellationToken);

                return true;
            }

            var (statusCode, title) = exception switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound, "Not Found"),

                ConflictException =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                BadRequestException =>
                    (StatusCodes.Status400BadRequest, "Bad Request"),

                UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),

                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unexpected error occurred.");
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,

                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message,

                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                cancellationToken: cancellationToken);


            return true;
        }
    }
}