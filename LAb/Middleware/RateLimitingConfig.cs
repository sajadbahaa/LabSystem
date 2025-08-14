using LAB_Buisness.Exceptions;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace LAb.Middleware
{
    public static class RateLimitingConfig
    {
        public static void AddCustomRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.User?.Identity?.Name
                                      ?? httpContext.Connection.RemoteIpAddress?.ToString()
                                      ?? "anonymous",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3,
                            Window = TimeSpan.FromSeconds(10),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        }));

                options.OnRejected = async (context, token) =>
                {
                    var env = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
                    var envelope = ApiEnvelope<object>.Fail(
                        message: "تم تجاوز عدد الطلبات المسموح بها. حاول لاحقاً.",
                        statusCode: StatusCodes.Status429TooManyRequests,
                        error: "RateLimited",
                        ctx: context.HttpContext);

                    context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    context.HttpContext.Response.StatusCode = envelope.StatusCode;
                    await context.HttpContext.Response.WriteAsJsonAsync(envelope, cancellationToken: token);
                };
            });

        }
    }

}
