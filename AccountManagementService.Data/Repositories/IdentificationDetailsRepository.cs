using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class IdentificationDetailsParams
    {
        public long IidSerialNo { get; init; }
        public string IidType { get; init; } = string.Empty;
        [Sensitive] public string IidNo { get; init; } = string.Empty;
        public DateTime? IidIssueDt { get; init; }
        public DateTime? IidExpiryDt { get; init; }
        public string? IidIssuePlace { get; init; }
        [Sensitive] public string? IidDet { get; init; }
        public string? IidVerifyFlg { get; init; }
        public string? IidBranchCode { get; init; }
        public string IidEnteredBy { get; init; } = string.Empty;
        public string IidModifiedBy { get; init; } = string.Empty;
        public string? DelFlag { get; init; }
        public long? IidJhAlias { get; init; }
        public string? IidBankType { get; init; }
        public string AppCaller { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_IID_INFO_IDEN_DTLS_EBA.</summary>
    public sealed class IdentificationDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IIdentificationDetailsRepository
    {
        Task<IdentificationDetailsOutput> ExecuteAsync(IdentificationDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class IdentificationDetailsRepository : IIdentificationDetailsRepository
    {
        public const string ProcedureName = "SP_IID_INFO_IDEN_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public IdentificationDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<IdentificationDetailsOutput> ExecuteAsync(IdentificationDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IID_SERIAL_NO",   OracleDbType.Int64,    p.IidSerialNo),
                ProcParam.In("V_IID_TYPE",        OracleDbType.Varchar2, p.IidType, 50),
                ProcParam.In("V_IID_NO",          OracleDbType.Varchar2, p.IidNo, 100),
                ProcParam.In("V_IID_ISSUE_DT",    OracleDbType.Date,     p.IidIssueDt?.Date),
                ProcParam.In("V_IID_EXPIRY_DT",   OracleDbType.Date,     p.IidExpiryDt?.Date),
                ProcParam.In("V_IID_ISSUE_PLACE", OracleDbType.Varchar2, p.IidIssuePlace, 100),
                ProcParam.In("V_IID_DET",         OracleDbType.Varchar2, p.IidDet, 500),
                ProcParam.In("V_IID_VERIFY_FLG",  OracleDbType.Char,     p.IidVerifyFlg, 10),
                ProcParam.In("V_IID_BRANCH_CODE", OracleDbType.Varchar2, p.IidBranchCode, 50),
                ProcParam.In("V_IID_ENTERED_BY",  OracleDbType.Varchar2, p.IidEnteredBy, 50),
                ProcParam.In("V_IID_MODIFIED_BY", OracleDbType.Varchar2, p.IidModifiedBy, 50),
                ProcParam.In("V_DEL_FLAG",        OracleDbType.Char,     p.DelFlag, 10),
                ProcParam.In("V_IID_JH_ALIAS",    OracleDbType.Int64,    p.IidJhAlias),
                ProcParam.In("V_IID_BANK_TYPE",   OracleDbType.Varchar2, p.IidBankType, 50),
                ProcParam.Out("V_SUCCESS_FLG",    OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",      OracleDbType.Varchar2, 4000),
                ProcParam.In("V_APP_CALLER",      OracleDbType.Varchar2, p.AppCaller, 100),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new IdentificationDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
