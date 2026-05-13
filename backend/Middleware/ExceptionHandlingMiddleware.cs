using System.Net;
using System.Text.Json;
using Backend.Application.DTOs;
using Backend.Application.Exceptions;

namespace Backend.Web.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        var response = context.Response;
        response.ContentType = "application/json";

        var apiResponse = new ApiResponse<object>();

        switch (exception)
        {
            case NotFoundException notFound:
                apiResponse = ApiResponse<object>.ErrorResponse(notFound.Message, (int)HttpStatusCode.NotFound);
                break;
            case BadRequestException badRequest:
                apiResponse = ApiResponse<object>.ErrorResponse(badRequest.Message, (int)HttpStatusCode.BadRequest);
                break;
            case UnauthorizedException unauthorized:
                apiResponse = ApiResponse<object>.ErrorResponse(unauthorized.Message, (int)HttpStatusCode.Unauthorized);
                break;
            case ForbiddenException forbidden:
                apiResponse = ApiResponse<object>.ErrorResponse(forbidden.Message, (int)HttpStatusCode.Forbidden);
                break;
            case ValidationException validation:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                apiResponse = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = validation.Errors.SelectMany(e => e.Value).ToList(),
                    ErrorDetails = validation.Errors,
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                await response.WriteAsync(JsonSerializer.Serialize(apiResponse));
                return;
            default:
                _logger.LogError(exception, "Unhandled exception");
                apiResponse = ApiResponse<object>.ErrorResponse("An unexpected error occurred", (int)HttpStatusCode.InternalServerError);
                break;
        }

        response.StatusCode = apiResponse.StatusCode;
        await response.WriteAsync(JsonSerializer.Serialize(apiResponse));
    }
}