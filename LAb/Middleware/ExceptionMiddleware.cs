using LAB_Buisness.Exceptions;
using Microsoft.EntityFrameworkCore;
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

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "DB error");
            await WriteEnvelope(context,
                ApiEnvelope<object>.Fail(
                    message: "لا يمكن إتمام العملية: هناك قيود علاقات تمنع التعديل/الحذف.",
                    statusCode: StatusCodes.Status409Conflict,
                    error: nameof(DbUpdateException),
                    ctx: context));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error");
            var msg = (_env.IsDevelopment())
                ? ex.Message
                : "حدث خطأ غير متوقع. الرجاء المحاولة لاحقًا.";

            await WriteEnvelope(context,
                ApiEnvelope<object>.Fail(
                    message: msg,
                    statusCode: StatusCodes.Status500InternalServerError,
                    error: ex.GetType().Name,
                    ctx: context));
        }
    }

    private static async Task WriteEnvelope(HttpContext ctx, ApiEnvelope<object> envelope)
    {
        ctx.Response.ContentType = "application/json; charset=utf-8";
        ctx.Response.StatusCode = envelope.StatusCode;
        await ctx.Response.WriteAsJsonAsync(envelope);
    }
}