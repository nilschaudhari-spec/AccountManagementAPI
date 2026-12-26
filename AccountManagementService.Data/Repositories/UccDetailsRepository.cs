using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class UccDetailsParams
    {
        public long IudSerialNo { get; init; }
        public string IudUccCd { get; init; } = string.Empty;
        [Sensitive] public string? IudMatchAccnt { get; init; }
        public string IudModifiedBy { get; init; } = string.Empty;
        public DateTime? IudModifyDt { get; init; }
        public string Caller { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_IUD_INFO_UCC_DTLS.</summary>
    public sealed class UccDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IUccDetailsRepository
    {
        Task<UccDetailsOutput> ExecuteAsync(UccDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class UccDetailsRepository : IUccDetailsRepository
    {
        public const string ProcedureName = "SP_IUD_INFO_UCC_DTLS";
        private readonly IStoredProcedureExecutor _executor;

        public UccDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<UccDetailsOutput> ExecuteAsync(UccDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IUD_SERIAL_NO",   OracleDbType.Int64,    p.IudSerialNo),
                ProcParam.In("V_IUD_UCC_CD",      OracleDbType.Varchar2, p.IudUccCd, 50),
                ProcParam.In("V_IUD_MATCH_ACCNT", OracleDbType.Varchar2, p.IudMatchAccnt, 50),
                ProcParam.In("V_IUD_MODIFIED_BY", OracleDbType.Varchar2, p.IudModifiedBy, 50),
                ProcParam.In("V_IUD_MODIFY_DT",   OracleDbType.Date,     p.IudModifyDt),
                ProcParam.In("V_CALLER",          OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.Out("V_SUCCESS_FLG",    OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",      OracleDbType.Varchar2, 4000),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new UccDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
