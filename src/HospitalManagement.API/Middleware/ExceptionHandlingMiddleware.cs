using System.Net;
using System.Text.Json;
using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.Exceptions;

namespace HospitalManagement.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext ctx, Exception ex)
    {
        var (statusCode, message, errors) = ex switch
        {
            NotFoundException     => ((int)HttpStatusCode.NotFound,    ex.Message, (List<string>?)null),
            BadRequestException e => ((int)HttpStatusCode.BadRequest,  ex.Message, e.Errors),
            ConflictException     => ((int)HttpStatusCode.Conflict,    ex.Message, null),
            UnauthorizedException => ((int)HttpStatusCode.Unauthorized,ex.Message, null),
            _ => ((int)HttpStatusCode.InternalServerError,
                  "An internal server error occurred", (List<string>?)null)
        };

        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode  = statusCode;

        var response = ApiResponse<object>.Fail(message, statusCode, errors);
        var json = JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await ctx.Response.WriteAsync(json);
    }
}