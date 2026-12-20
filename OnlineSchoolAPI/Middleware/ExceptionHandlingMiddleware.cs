using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace OnlineSchoolAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            ILogger<ExceptionHandlingMiddleware> logger,
            RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Произошло необработанное исключение: {Message}",
                    ex.Message);

                if (context.Response.HasStarted)
                    throw;

                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception exception)
        {
            context.Response.Clear();

            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

            var response = new ProblemDetails()
            {
                Title = "Internal Server Error",
                Detail = "Произошла внутренняя ошибка сервера.",
                Instance = context.Request.Path
            };

            switch (exception)
            {
                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    response.Title = "Not Found";
                    response.Detail = "Запрашиваемый ресурс не найден.";
                    break;

                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    response.Title = "Bad Request";
                    response.Detail = "Некорректные данные запроса.";
                    break;

                case DbUpdateException dbException
                    when dbException.InnerException is PostgresException postgresException
                    && postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation:

                    statusCode = HttpStatusCode.BadRequest;
                    response.Title = "Bad Request";
                    response.Detail = "Нарушена связь между сущностями.";
                    break;
            }

            response.Status = (int)statusCode;
            response.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(response,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            await context.Response.WriteAsync(json);
        }
    }
}