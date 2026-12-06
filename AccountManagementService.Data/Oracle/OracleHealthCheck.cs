using AccountManagementService.CrossCutting.Attributes;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AccountManagementService.Data.Oracle
{
    [NoLog]
    public sealed class OracleHealthCheck : IHealthCheck
    {
        private readonly IOracleConnectionFactory _factory;
        public OracleHealthCheck(IOracleConnectionFactory factory) => _factory = factory;

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
        {
            try
            {
                await using var conn = await _factory.OpenAsync(ct);
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT 1 FROM DUAL";
                cmd.CommandTimeout = 5;
                await cmd.ExecuteScalarAsync(ct);
                return HealthCheckResult.Healthy();
            }
            catch
            {
                // Deliberately no exception detail in the result (information disclosure).
                return HealthCheckResult.Unhealthy("Oracle unavailable");
            }
        }
    }
}
