using System.Net;
using System.Text.Json;
using static LAB_Buisness.Exceptions.CustomExceptions;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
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
            _logger.LogError(ex, "Unhandled exception for path {Path}", context.Request.Path);

            context.Response.ContentType = "application/json";

            int statusCode = ex switch
            {
                BadRequestException => (int)HttpStatusCode.BadRequest,
                NotFoundException => (int)HttpStatusCode.NotFound,
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                ConflictException => (int)HttpStatusCode.Conflict,
                ForbiddenException => (int)HttpStatusCode.Forbidden,
                ExpectationFailedException => (int)HttpStatusCode.ExpectationFailed,
                RequestTimeoutException => (int)HttpStatusCode.RequestTimeout,
                InternalServerErrorException => (int)HttpStatusCode.InternalServerError,

                _ => (int)HttpStatusCode.InternalServerError,
            };
            context.Response.StatusCode = statusCode;

            var errorResponse = new LAB_Buisness.Exceptions.ErrorResponse
            {
                StatusCode = statusCode,
                Message = (statusCode == 500 && !_env.IsDevelopment())
                 ? "حدث خطأ غير متوقع. الرجاء المحاولة لاحقًا."
                 : ex.Message,
                Error = ex.GetType().Name,
                Details = _env.IsDevelopment() ? ex.StackTrace : null,
                Path = _env.IsDevelopment() ? context.Request.Path : null
            };


            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, options));
        }
    }

}
