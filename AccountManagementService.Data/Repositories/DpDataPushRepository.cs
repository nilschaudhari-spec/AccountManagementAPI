using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class DpDataPushParams
    {
        public string AppCaller { get; init; } = string.Empty;
        [Sensitive] public string DpClientId { get; init; } = string.Empty;
        public string SerialNo { get; init; } = string.Empty;
        [Sensitive] public string? Mobile { get; init; }
        [Sensitive] public string? Email { get; init; }
        public string? Type { get; init; }
        public string? UpdateFlag { get; init; }
        public string EnteredBy { get; init; } = string.Empty;
        public string? RecordType { get; init; }
    }

    /// <summary>OUT parameters of SP_IDDP_INFO_DP_DATA_PUSH_EBA.</summary>
    public sealed class DpDataPushOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IDpDataPushRepository
    {
        Task<DpDataPushOutput> ExecuteAsync(DpDataPushParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class DpDataPushRepository : IDpDataPushRepository
    {
        public const string ProcedureName = "SP_IDDP_INFO_DP_DATA_PUSH_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public DpDataPushRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<DpDataPushOutput> ExecuteAsync(DpDataPushParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_APP_CALLER",  OracleDbType.Varchar2, p.AppCaller, 100),
                ProcParam.In("V_DPCLIENT_ID", OracleDbType.Varchar2, p.DpClientId, 50),
                ProcParam.In("V_SERIAL_NO",   OracleDbType.Varchar2, p.SerialNo, 50),
                ProcParam.In("V_MOBILE",      OracleDbType.Varchar2, p.Mobile, 30),
                ProcParam.In("V_EMAIL",       OracleDbType.Varchar2, p.Email, 200),
                ProcParam.In("V_TYPE",        OracleDbType.Varchar2, p.Type, 50),
                ProcParam.In("V_UPDATEFLAG",  OracleDbType.Varchar2, p.UpdateFlag, 20),
                ProcParam.In("V_ENTERED_BY",  OracleDbType.Varchar2, p.EnteredBy, 50),
                ProcParam.Out("V_SUCCESS_FLG", OracleDbType.Char,    20),
                ProcParam.Out("V_ERROR_MSG",  OracleDbType.Varchar2, 4000),
                ProcParam.In("V_RECORD_TYPE", OracleDbType.Varchar2, p.RecordType, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new DpDataPushOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
