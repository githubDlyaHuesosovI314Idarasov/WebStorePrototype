using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace WebStorePrototype.Server.Extensions
{
    public static class RateLimitingExtensions
    {
        public static IServiceCollection AddPhoneRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, ct) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";
                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        code = "TOO_MANY_REQUESTS",
                        message = "Too many requests. Try again later."
                    }, ct);
                };

                // Kept for the existing email/password endpoints that use [EnableRateLimiting("sensitive")].
                options.AddPolicy("sensitive", context => Partition(context, permitLimit: 10, TimeSpan.FromMinutes(1)));
                options.AddPolicy("phone-request", context => Partition(context, permitLimit: 3, TimeSpan.FromMinutes(1)));
                options.AddPolicy("phone-confirm", context => Partition(context, permitLimit: 6, TimeSpan.FromMinutes(1)));
            });

            return services;
        }

        private static RateLimitPartition<String> Partition(HttpContext context, Int32 permitLimit, TimeSpan window)
        {
            var userId = context.User.FindFirst("sub")?.Value;
            var partitionKey = userId ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous";

            return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true
            });
        }
    }
}
