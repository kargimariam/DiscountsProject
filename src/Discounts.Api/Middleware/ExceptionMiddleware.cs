using Discounts.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;


namespace Discounts.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = exception switch
            {
                ValidationException => HttpStatusCode.BadRequest,
                BusinessException => HttpStatusCode.BadRequest,
                NotFoundException => HttpStatusCode.NotFound,
                UnauthorizedException => HttpStatusCode.Unauthorized,
                ForbiddenException => HttpStatusCode.Forbidden,
                _ => HttpStatusCode.InternalServerError
            };

            var problem = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = GetTitle(exception),
                Detail = statusCode == HttpStatusCode.InternalServerError
                     ? "An unexpected error occurred. Please contact support."
                     : exception.Message,
                Instance = context.Request.Path
            };

            problem.Extensions.Add("traceId", context.TraceIdentifier);

            if (exception is ValidationException valEx)
            {
                var errors = valEx.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());

                problem.Extensions.Add("errors", errors);
            }


            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(exception, "Unhandled Exception at {Path}", context.Request.Path);
            else
                _logger.LogWarning("API Warning: {Message} at {Path}", exception.Message, context.Request.Path);



            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem, jsonOptions));

        }

        private static string GetTitle(Exception ex) => ex switch
        {
            ValidationException => "Validation Error",
            BusinessException => "Business Rule Violation",
            NotFoundException => "Resource Not Found",
            UnauthorizedException => "Unauthorized",
            ForbiddenException => "Forbidden",
            _ => "Server Error"
        };

    }
}
