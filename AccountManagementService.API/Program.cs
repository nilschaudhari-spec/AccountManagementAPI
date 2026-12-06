using AccountManagementService.API.Middleware;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.API.Shared.Middleware;
using AccountManagementService.Business;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data;
using Scalar.AspNetCore;

namespace AccountManagementService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddTransient(typeof(IAppLogger<>), typeof(AppLogger<>));
            builder.AddEnterpriseLogging();
            builder.Services.AddHttpContextAccessor();

            // Security: Kestrel limits, trusted proxies, rate limiting, CORS, HSTS, validation filter
            builder.AddApiSecurity();

            // Load Oracle procedure allow-list from dedicated JSON file (fail-closed if absent)
            var allowedProceduresFile = builder.Configuration.GetValue<string>("Oracle:AllowedProceduresFile")
                ?? "allowed-procedures.json";
            if (string.IsNullOrWhiteSpace(allowedProceduresFile) ||
                allowedProceduresFile.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                throw new InvalidOperationException("Oracle:AllowedProceduresFile is invalid.");
            }
            builder.Configuration.AddJsonFile(allowedProceduresFile.Trim(), optional: true, reloadOnChange: true);

            // Data + business
            builder.Services.AddOracleData(builder.Configuration);
            builder.Services.AddBusinessServices();
            builder.Services.AddOpenApi();

            var app = builder.Build();
            app.UseEnterpriseLogging();

            // ---- Pipeline order matters ----
            app.UseForwardedHeaders();                       // 1. real client IP/scheme (trusted proxies only)
            app.UseMiddleware<SecurityHeadersMiddleware>();  // 2. headers on every response, incl. errors
            app.UseMiddleware<ExceptionMiddleware>();        // 3. no stack traces / ORA- errors to clients

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }
            app.UseHttpsRedirection();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(o => o.WithTitle("Account Management Service API").WithTheme(ScalarTheme.BluePlanet));
                app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Account Management API v1"));
            }

            app.UseCors();
            app.UseMiddleware<CorrelationAndTraceMiddleware>();
            app.UseRateLimiter();                            // before API key: throttles key brute-forcing
            app.UseMiddleware<ApiKeyMiddleware>();
            app.UseAuthorization();

            app.MapControllers();

            // Liveness is public & minimal; readiness (Oracle) is restricted to internal hosts AND loopback/private callers.
            app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
            app.MapHealthChecks("/health/ready", new() { Predicate = r => r.Tags.Contains("ready") })
               .RequireHost(app.Configuration.GetSection("Security:InternalHosts").Get<string[]>() ?? ["localhost"])
               .AddEndpointFilter(async (ctx, next) =>
               {
                   var remoteIp = ctx.HttpContext.Connection.RemoteIpAddress;
                   var normalizedIp = remoteIp is not null && remoteIp.IsIPv4MappedToIPv6 ? remoteIp.MapToIPv4() : remoteIp;
                   if (normalizedIp is null || !System.Net.IPAddress.IsLoopback(normalizedIp))
                       return Results.NotFound();
                   return await next(ctx);
               });

            app.Run();
        }
    }
}
