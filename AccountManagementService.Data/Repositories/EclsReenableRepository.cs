using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed record EclsReenableParams(string Caller, string SerialNo, string Flag);

    /// <summary>OUT parameters of SP_REENABLE_FOR_ECLS_INCRMNTL.</summary>
    public sealed class EclsReenableOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IEclsReenableRepository
    {
        Task<EclsReenableOutput> ExecuteAsync(EclsReenableParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class EclsReenableRepository : IEclsReenableRepository
    {
        public const string ProcedureName = "SP_REENABLE_FOR_ECLS_INCRMNTL";
        private readonly IStoredProcedureExecutor _executor;

        public EclsReenableRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<EclsReenableOutput> ExecuteAsync(EclsReenableParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_CALLER",      OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.In("V_SERIAL_NO",   OracleDbType.Varchar2, p.SerialNo, 50),
                ProcParam.In("V_FLAG",        OracleDbType.Varchar2, p.Flag, 20),
                ProcParam.Out("V_SUCCESS_FLG", OracleDbType.Char,    20),
                ProcParam.Out("V_ERROR_MSG",  OracleDbType.Varchar2, 4000),
            ], ct,
            // Procedure inserts/updates status table; commit only when V_SUCCESS_FLG indicates success.
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new EclsReenableOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
