using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Common.Exceptions;
using Shared.Common.Models;
using System.Net;

namespace Shared.Infrastructure.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            var statusCode = HttpStatusCode.InternalServerError;
            var response = new ApiResponse<object>();
            response.TraceId = context.TraceIdentifier;

            switch (exception)
            {
                case NotFoundException notFound:
                    statusCode = HttpStatusCode.NotFound;
                    response.Message = notFound.Message;
                    response.Errors = new List<string> { notFound.Message };
                    _logger.LogWarning("Not found: {Message}", notFound.Message);
                    break;

                case ValidationException validation:
                    statusCode = HttpStatusCode.BadRequest;
                    response.Message = validation.Message;
                    if (validation.Details is List<string> errors)
                        response.Errors = errors;
                    else
                        response.Errors = new List<string> { validation.Message };
                    _logger.LogWarning("Validation error: {Message}", validation.Message);
                    break;

                case UnauthorizedException unauthorized:
                    statusCode = HttpStatusCode.Unauthorized;
                    response.Message = unauthorized.Message;
                    response.Errors = new List<string> { unauthorized.Message };
                    _logger.LogWarning("Unauthorized access: {Message}", unauthorized.Message);
                    break;

                case ForbiddenException forbidden:
                    statusCode = HttpStatusCode.Forbidden;
                    response.Message = forbidden.Message;
                    response.Errors = new List<string> { forbidden.Message };
                    _logger.LogWarning("Forbidden access: {Message}", forbidden.Message);
                    break;

                case DomainException domain:
                    statusCode = HttpStatusCode.BadRequest;
                    response.Message = domain.Message;
                    response.Errors = new List<string> { domain.Message };
                    _logger.LogWarning("Domain exception: {Message}", domain.Message);
                    break;

                default:
                    response.Message = "An error occurred while processing your request.";
                    response.Errors = new List<string> { exception.Message };
                    _logger.LogError(exception, "Unhandled exception occurred");
                    break;
            }

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var jsonResponse = JsonConvert.SerializeObject(response, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
