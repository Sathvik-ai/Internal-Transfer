using System.Net;
using System.Text.Json;
using Nalashaa.WarehouseManagement.Domain.Exceptions;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        int statusCode;
        string title;

        switch (ex)
        {
            case TransferBusinessException:
                statusCode = (int)HttpStatusCode.Conflict;           // 409
                title = "Business Rule Violation";
                break;

            case InvalidOperationException:
                statusCode = (int)HttpStatusCode.BadRequest;         // 400
                title = "Invalid Operation";
                break;

            default:
                statusCode = (int)HttpStatusCode.InternalServerError; // 500
                title = "Internal Server Error";
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var body = new
        {
            status = statusCode,
            title,
            detail = _env.IsDevelopment() ? ex.Message : MaskMessage(ex, statusCode),
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(body, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }

    private static string MaskMessage(Exception ex, int statusCode)
        => statusCode == (int)HttpStatusCode.InternalServerError
            ? "An unexpected error occurred. Please contact support."
            : ex.Message;
}
