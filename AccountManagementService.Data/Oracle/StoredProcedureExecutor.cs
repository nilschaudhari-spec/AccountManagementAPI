using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.CrossCutting.Logging;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace AccountManagementService.Data.Oracle
{
    public interface IStoredProcedureExecutor
    {
        /// <summary>Executes a procedure and returns its OUT parameters (keyed by parameter name, case-insensitive).</summary>
        Task<IReadOnlyDictionary<string, object?>> ExecuteAsync(
            string procedure, IEnumerable<ProcParam> parameters, CancellationToken ct = default,
            Func<IReadOnlyDictionary<string, object?>, bool>? commitWhen = null);

        /// <summary>Executes a procedure that returns a SYS_REFCURSOR and maps each row.</summary>
        Task<IReadOnlyList<T>> QueryAsync<T>(
            string procedure, IEnumerable<ProcParam> parameters, Func<DbDataReader, T> map, CancellationToken ct = default);
    }

    [NoLog]
    public sealed partial class StoredProcedureExecutor : IStoredProcedureExecutor
    {
        // [SCHEMA.][PACKAGE.]PROCEDURE - Oracle identifiers only (up to 128 chars since Oracle 12.2), no quotes/spaces/semicolons.
        [GeneratedRegex(@"\A[A-Za-z][A-Za-z0-9_$#]{0,127}(\.[A-Za-z][A-Za-z0-9_$#]{0,127}){0,2}\z")]
        private static partial Regex ProcedureNameRegex();

        [GeneratedRegex(@"\A[A-Za-z][A-Za-z0-9_$#]{0,127}\z")]
        private static partial Regex ParamNameRegex();

        private readonly IOracleConnectionFactory _factory;
        private readonly OracleOptions _options;
        private readonly HashSet<string> _allowed;
        private readonly IAppLogger<StoredProcedureExecutor> _logger;

        public StoredProcedureExecutor(
            IOracleConnectionFactory factory,
            IOptionsSnapshot<OracleOptions> options,
            IAppLogger<StoredProcedureExecutor> logger)
        {
            _factory = factory;
            _options = options.Value;
            _logger = logger;
            _allowed = new HashSet<string>(_options.AllowedProcedures, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<IReadOnlyDictionary<string, object?>> ExecuteAsync(
            string procedure, IEnumerable<ProcParam> parameters, CancellationToken ct = default,
            Func<IReadOnlyDictionary<string, object?>, bool>? commitWhen = null)
        {
            ValidateProcedure(procedure);
            var list = parameters.ToList();

            await using var connection = await _factory.OpenAsync(ct);
            // ODP.NET does not auto-commit: uncommitted work is ROLLED BACK when the connection closes.
            await using var tx = commitWhen is null ? null : (OracleTransaction)await connection.BeginTransactionAsync(ct);
            await using var command = BuildCommand(connection, procedure, list);
            if (tx is not null) command.Transaction = tx;

            try
            {
                await command.ExecuteNonQueryAsync(ct);
                var outputs = ReadOutputs(command);

                if (tx is not null)
                {
                    if (commitWhen!(outputs)) await tx.CommitAsync(ct);
                    else await tx.RollbackAsync(ct);
                }
                return outputs;
            }
            catch (OracleException ex)
            {
                throw Wrap(procedure, ex);
            }
        }

        public async Task<IReadOnlyList<T>> QueryAsync<T>(
            string procedure, IEnumerable<ProcParam> parameters, Func<DbDataReader, T> map, CancellationToken ct = default)
        {
            ValidateProcedure(procedure);
            var list = parameters.ToList();

            await using var connection = await _factory.OpenAsync(ct);
            await using var command = BuildCommand(connection, procedure, list);

            try
            {
                await using var reader = await command.ExecuteReaderAsync(ct);
                var rows = new List<T>();
                while (await reader.ReadAsync(ct))
                {
                    rows.Add(map(reader));
                }
                return rows;
            }
            catch (OracleException ex)
            {
                throw Wrap(procedure, ex);
            }
        }

        private OracleCommand BuildCommand(OracleConnection connection, string procedure, List<ProcParam> parameters)
        {
            var command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;   // never CommandType.Text
            command.CommandText = procedure;                      // validated + allow-listed
            command.BindByName = true;
            command.CommandTimeout = _options.CommandTimeoutSeconds;

            foreach (var p in parameters)
            {
                if (!ParamNameRegex().IsMatch(p.Name))
                    throw new ArgumentException($"Invalid parameter name '{p.Name}'.");

                var op = new OracleParameter(p.Name, p.Type) { Direction = p.Direction };
                if (p.Size > 0) op.Size = p.Size;
                if (p.Direction is ParameterDirection.Input or ParameterDirection.InputOutput)
                    op.Value = p.Value ?? DBNull.Value;
                command.Parameters.Add(op);
            }
            return command;
        }

        private void ValidateProcedure(string procedure)
        {
            if (string.IsNullOrWhiteSpace(procedure) || !ProcedureNameRegex().IsMatch(procedure))
                throw new ArgumentException("Invalid stored procedure name.");

            if (!_allowed.Contains(procedure))
            {
                _logger.AuditWarning("Blocked execution of non-allow-listed procedure {Procedure}", procedure);
                throw new UnauthorizedAccessException("Stored procedure is not permitted.");
            }
        }

        private static Dictionary<string, object?> ReadOutputs(OracleCommand command)
        {
            var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (OracleParameter p in command.Parameters)
            {
                if (p.Direction is ParameterDirection.Output or ParameterDirection.InputOutput or ParameterDirection.ReturnValue
                    && p.OracleDbType != OracleDbType.RefCursor)
                {
                    result[p.ParameterName] = Unwrap(p.Value);
                }
            }
            return result;
        }

        // ODP.NET returns Oracle-specific structs for OUT parameters; convert to plain CLR values.
        private static object? Unwrap(object? value) => value switch
        {
            null or DBNull => null,
            OracleDecimal d => d.IsNull ? null : d.Value,
            OracleString s => s.IsNull ? null : s.Value,
            OracleDate dt => dt.IsNull ? null : dt.Value,
            OracleTimeStamp ts => ts.IsNull ? null : ts.Value,
            OracleClob c => c.IsNull ? null : c.Value,
            _ => value
        };

        // Do not leak ORA- messages / schema details to callers; log them server-side only.
        private Exception Wrap(string procedure, OracleException ex)
        {
            _logger.BusinessError(ex, "Oracle procedure {Procedure} failed with ORA-{Code}", procedure, ex.Number);

            // ORA-20000..20999 are application errors raised intentionally via RAISE_APPLICATION_ERROR.
            return ex.Number is >= 20000 and <= 20999
                ? new InvalidOperationException(ex.Message.Split('\n')[0].Replace($"ORA-{ex.Number}: ", ""), ex)
                : new DataException("A database error occurred.", ex);
        }
    }
}
