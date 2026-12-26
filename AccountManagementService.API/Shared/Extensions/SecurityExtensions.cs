using System.Net;
using System.Threading.RateLimiting;
using AccountManagementService.API.Features.Users;
using AccountManagementService.API.Shared.Filters;
using FluentValidation;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Shared.Extensions
{
    public static class SecurityExtensions
    {
        public const string DefaultPolicy = "default";
        public const string StrictPolicy = "strict";

        public static WebApplicationBuilder AddApiSecurity(this WebApplicationBuilder builder)
        {
            var config = builder.Configuration;

            // ---- Kestrel hardening: no Server header, bounded request sizes/timeouts (DoS, slow-loris) ----
            builder.WebHost.ConfigureKestrel(k =>
            {
                k.AddServerHeader = false;
                k.Limits.MaxRequestBodySize = 1 * 1024 * 1024;               // 1 MB
                k.Limits.MaxRequestHeadersTotalSize = 16 * 1024;
                k.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(15);
                k.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(60);
                k.Limits.MinRequestBodyDataRate = new(bytesPerSecond: 240, gracePeriod: TimeSpan.FromSeconds(10));
            });

            // ---- Trusted proxies for X-Forwarded-* (prevents client IP / scheme spoofing) ----
            builder.Services.Configure<ForwardedHeadersOptions>(o =>
            {
                o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                o.ForwardLimit = 1;
                o.KnownIPNetworks.Clear();
                o.KnownProxies.Clear();
                foreach (var entry in config.GetSection("Security:TrustedProxies").Get<string[]>() ?? [])
                {
                    if (System.Net.IPNetwork.TryParse(entry, out var network))
                        o.KnownIPNetworks.Add(network);
                    else if (IPAddress.TryParse(entry, out var addr))
                        o.KnownProxies.Add(addr);
                }
            });

            // ---- Rate limiting per client IP (sliding window avoids 2x boundary bursts) ----
            var permit = config.GetValue("Security:RateLimit:PermitPerMinute", 120);
            var strict = config.GetValue("Security:RateLimit:StrictPermitPerMinute", 20);
            builder.Services.AddRateLimiter(o =>
            {
                o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                    RateLimitPartition.GetSlidingWindowLimiter(PartitionKey(ctx), _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = permit,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 4,
                        QueueLimit = 0
                    }));
                o.AddPolicy(StrictPolicy, ctx =>
                    RateLimitPartition.GetSlidingWindowLimiter(PartitionKey(ctx), _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = strict,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 4,
                        QueueLimit = 0
                    }));
            });

            // ---- CORS: deny by default; allow only configured origins ----
            var origins = config.GetSection("Security:Cors:AllowedOrigins").Get<string[]>() ?? [];
            builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
            {
                if (origins.Length > 0)
                    p.WithOrigins(origins).WithMethods("GET", "POST", "PUT", "DELETE").WithHeaders("Content-Type", "X-Api-Key", "X-Correlation-Id");
            }));

            // ---- HSTS ----
            builder.Services.AddHsts(o => { o.MaxAge = TimeSpan.FromDays(365); o.IncludeSubDomains = true; });

            // ---- Input validation wired into MVC ----
            builder.Services.AddScoped<IValidator<CreateUserRequest>, CreateUserRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.Accounts.CreateAccountRequest>, Features.Accounts.CreateAccountRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.Ucc.UccRedownloadRequest>, Features.Ucc.UccRedownloadRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.NameDob.NameDobRequest>, Features.NameDob.NameDobRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.MobileValidation.MobileValidationRequest>, Features.MobileValidation.MobileValidationRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.EclsReenable.EclsReenableRequest>, Features.EclsReenable.EclsReenableRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.Cersai.CersaiReqDtlsRequest>, Features.Cersai.CersaiReqDtlsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.NonIciciAccount.NonIciciAccountRequest>, Features.NonIciciAccount.NonIciciAccountRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.FnoCdxValidation.FnoCdxValidationRequest>, Features.FnoCdxValidation.FnoCdxValidationRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.PersonalDetails.PersonalDetailsRequest>, Features.PersonalDetails.PersonalDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.ClientDetails.ClientDetailsRequest>, Features.ClientDetails.ClientDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.KraDetails.KraDetailsRequest>, Features.KraDetails.KraDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.AddressDetails.AddressDetailsRequest>, Features.AddressDetails.AddressDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.IdentificationDetails.IdentificationDetailsRequest>, Features.IdentificationDetails.IdentificationDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.AccountInfo.AccountInfoRequest>, Features.AccountInfo.AccountInfoRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.GenerateOio.GenerateOioRequest>, Features.GenerateOio.GenerateOioRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.GenerateInsta.GenerateInstaRequest>, Features.GenerateInsta.GenerateInstaRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.UccDetails.UccDetailsRequest>, Features.UccDetails.UccDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.AgreementDetails.AgreementDetailsRequest>, Features.AgreementDetails.AgreementDetailsRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.CustomerAddressInfo.CustomerAddressInfoRequest>, Features.CustomerAddressInfo.CustomerAddressInfoRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.NpsInternalTransfer.NpsInternalTransferRequest>, Features.NpsInternalTransfer.NpsInternalTransferRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.NpsRegistration.NpsRegistrationRequest>, Features.NpsRegistration.NpsRegistrationRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.OnlineProductUpgrade.OnlineProductUpgradeRequest>, Features.OnlineProductUpgrade.OnlineProductUpgradeRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.CustomerAccountInfo.CustomerAccountInfoRequest>, Features.CustomerAccountInfo.CustomerAccountInfoRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.SelfHelpRekyc.SelfHelpRekycRequest>, Features.SelfHelpRekyc.SelfHelpRekycRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.DpDataPush.DpDataPushRequest>, Features.DpDataPush.DpDataPushRequestValidator>();
            builder.Services.AddScoped<IValidator<Features.NriMatchScheme.NriMatchSchemeRequest>, Features.NriMatchScheme.NriMatchSchemeRequestValidator>();
            builder.Services.AddControllers(o => o.Filters.Add<ValidationFilter>());
            builder.Services.AddProblemDetails();

            return builder;
        }

        // Partition by IP: the limiter runs BEFORE API-key auth so key brute-forcing is throttled too.
        private static string PartitionKey(HttpContext ctx) =>
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
