using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace USR.Services
{
    public sealed class GlobalExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly RequestDelegate _next;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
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
            catch (SqlException ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.BadRequest, "Database query failed");
            }
            catch (UnauthorizedAccessException ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.Unauthorized, "Access denied");
            }
            catch (ValidationException ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.BadRequest, "Validation failed", ex.ValidationResult?.ErrorMessage);
            }
            catch (KeyNotFoundException ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.NotFound, "Resource not found");
            }
            catch (NotImplementedException ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.NotImplemented, "Feature not implemented");
            }
            catch (Exception ex)
            {
                await HandleAndLog(context, ex, HttpStatusCode.InternalServerError, "An unexpected error occurred");
            }
        }

        private async Task HandleAndLog(HttpContext context, Exception ex, HttpStatusCode status, string title, string? detail = null)
        {
            // Log to console and Elmah
            _logger.LogError(ex, title);
            context.RaiseError(ex);
            ElmahExtensions.RaiseError(ex);

            await HandleExceptionAsync(context, ex, status, title, detail);
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception,
            HttpStatusCode statusCode,
            string title,
            string? detail = null)
        {
            var isApiRequest = context.Request.Path.StartsWithSegments("/api");

            if (isApiRequest)
            {
                // Return JSON ProblemDetails for API
                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = (int)statusCode;

                var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails
                {
                    Status = (int)statusCode,
                    Title = title,
                    Detail = detail ?? exception.Message,
                    Instance = context.Request.Path
                };

                var json = System.Text.Json.JsonSerializer.Serialize(problem, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                await context.Response.WriteAsync(json);
            }
            else
            {
                // Redirect MVC/non-API users to a friendly error page
                context.Response.Redirect($"/Home/Error?message={WebUtility.UrlEncode(exception.Message)}");
            }
        }
    }
}
