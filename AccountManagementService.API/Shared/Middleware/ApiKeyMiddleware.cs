using System.Security.Cryptography;
using System.Text;
using AccountManagementService.API.Shared.Helpers;
using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.API.Shared.Middleware
{
    /// <summary>
    /// API key authentication.
    ///  - Config stores SHA-256 hashes of keys (never plaintext). Hash: lowercase hex of SHA256(utf8(key)).
    ///  - Comparison is constant-time (no timing side channel).
    ///  - [RequireApiKey("Client_NSE")] restricts an endpoint to the listed clients.
    ///  - Secrets belong in env vars / vault: ApiKeySettings__Clients__Client_NSE=&lt;sha256 hex&gt;
    /// </summary>
    [NoLog]
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiKeyMiddleware> _logger;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var (isRequired, allowedClients) = EndPointMetadataHelper.GetApiKeySettings(context);
            if (!isRequired)
            {
                await _next(context);
                return;
            }

            var headerName = _configuration.GetValue<string>("ApiKeySettings:HeaderName") ?? "X-Api-Key";
            if (!context.Request.Headers.TryGetValue(headerName, out var values) ||
                string.IsNullOrWhiteSpace(values.ToString()) || values.Count != 1 || values.ToString().Length > 256)
            {
                await Reject(context, StatusCodes.Status401Unauthorized, "Unauthorized");
                return;
            }

            var configuredClients = _configuration.GetSection("ApiKeySettings:Clients").Get<Dictionary<string, string>>();
            var clients = configuredClients?
                .Select(kvp => (Name: kvp.Key, Parsed: TryParseHex(kvp.Value, out var bytes) ? bytes : null))
                .Where(x => x.Parsed is not null)
                .ToList();

            if (clients is null || clients.Count == 0)
            {
                _logger.LogCritical("ApiKeySettings:Clients has no valid key hashes configured; rejecting request.");
                await Reject(context, StatusCodes.Status503ServiceUnavailable, "Service unavailable");
                return;
            }

            var incomingHash = SHA256.HashData(Encoding.UTF8.GetBytes(values.ToString().Trim()));

            string? matchedClient = null;
            foreach (var (name, stored) in clients)   // no early exit: constant work per client
            {
                if (CryptographicOperations.FixedTimeEquals(incomingHash, stored!))
                {
                    matchedClient = name;
                }
            }

            if (matchedClient is null ||
                (allowedClients.Length > 0 && !allowedClients.Contains(matchedClient, StringComparer.Ordinal)))
            {
                // Same response for "unknown key" and "key not allowed here" (no oracle for attackers).
                _logger.LogWarning("Rejected API key from {RemoteIp} for {Path}",
                    context.Connection.RemoteIpAddress, context.Request.Path.Value);
                await Reject(context, StatusCodes.Status403Forbidden, "Forbidden");
                return;
            }

            context.Items["ApiClientName"] = matchedClient;
            await _next(context);
        }

        private static bool TryParseHex(string? hex, out byte[] bytes)
        {
            bytes = [];
            if (string.IsNullOrWhiteSpace(hex) || hex.Length != 64) return false;
            try { bytes = Convert.FromHexString(hex); return true; }
            catch (FormatException) { return false; }
        }

        private static Task Reject(HttpContext context, int status, string title)
        {
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(new { status, title });
        }
    }
}
