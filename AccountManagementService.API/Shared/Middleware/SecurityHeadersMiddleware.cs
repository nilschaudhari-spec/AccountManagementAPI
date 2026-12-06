using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.API.Shared.Middleware
{
    /// <summary>Adds defensive HTTP response headers (OWASP Secure Headers Project).</summary>
    [NoLog]
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        public SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var h = context.Response.Headers;
                h["X-Content-Type-Options"] = "nosniff";
                h["X-Frame-Options"] = "DENY";
                h["Referrer-Policy"] = "no-referrer";
                h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
                h["Cross-Origin-Resource-Policy"] = "same-origin";

                // API responses are JSON: lock CSP down fully. Dev docs UIs (Scalar/Swagger) need inline scripts in Development only.
                var path = context.Request.Path;
                var isDevDocs = _env.IsDevelopment() &&
                                (path.StartsWithSegments("/scalar") || path.StartsWithSegments("/swagger"));
                if (!isDevDocs)
                {
                    h["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
                    h["Cache-Control"] = "no-store";   // account data must not be cached by proxies/browsers
                }

                h.Remove("Server");
                h.Remove("X-Powered-By");
                return Task.CompletedTask;
            });

            return _next(context);
        }
    }
}
