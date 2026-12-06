using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class CersaiReqDtlsParams
    {
        [Sensitive] public string PanNo { get; init; } = string.Empty;
        public string Caller { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA.</summary>
    public sealed class CersaiReqDtlsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface ICersaiReqDtlsRepository
    {
        Task<CersaiReqDtlsOutput> ExecuteAsync(CersaiReqDtlsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class CersaiReqDtlsRepository : ICersaiReqDtlsRepository
    {
        public const string ProcedureName = "SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public CersaiReqDtlsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<CersaiReqDtlsOutput> ExecuteAsync(CersaiReqDtlsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_PAN_NO",       OracleDbType.Varchar2, p.PanNo, 20),
                ProcParam.In("V_CALLER",       OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.Out("V_SUCCESS_FLG", OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",   OracleDbType.Varchar2, 4000),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new CersaiReqDtlsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
