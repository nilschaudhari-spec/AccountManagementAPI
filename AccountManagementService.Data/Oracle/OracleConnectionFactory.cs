using AccountManagementService.CrossCutting.Attributes;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Oracle
{
    public interface IOracleConnectionFactory
    {
        Task<OracleConnection> OpenAsync(CancellationToken ct = default);
    }

    [NoLog]
    public sealed class OracleConnectionFactory : IOracleConnectionFactory
    {
        private readonly string _connectionString;

        public OracleConnectionFactory(IOptions<OracleOptions> options)
        {
            // Apply safe pool defaults without overriding what the operator configured.
            var builder = new OracleConnectionStringBuilder(options.Value.ConnectionString);
            if (builder.ConnectionTimeout <= 0) builder.ConnectionTimeout = 15;
            if (builder.MaxPoolSize <= 0) builder.MaxPoolSize = 50;
            _connectionString = builder.ConnectionString;
        }

        public async Task<OracleConnection> OpenAsync(CancellationToken ct = default)
        {
            var connection = new OracleConnection(_connectionString);
            try
            {
                await connection.OpenAsync(ct);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
