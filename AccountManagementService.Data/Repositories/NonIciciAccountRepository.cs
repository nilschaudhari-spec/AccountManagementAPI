using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class NonIciciAccountParams
    {
        public long InaiSerialNo { get; init; }
        public long? InaiBnkCode { get; init; }
        [Sensitive] public string InaiBnkAccountNo { get; init; } = string.Empty;
        public string? InaiBnkBranchName { get; init; }
        public string? InaiType { get; init; }
        public string? InaiMicrCd { get; init; }
        public string? InaiDefaultAccountFlg { get; init; }
        public string? InaiActiveFlg { get; init; }
        public string? InaiTypeOfProofMi { get; init; }
        public string? InaiOtherRemarks { get; init; }
        public string? InaiAccTyp { get; init; }
        public string? InaiIfscCd { get; init; }
        public string InaiEnteredBy { get; init; } = string.Empty;
        public string InaiModifiedBy { get; init; } = string.Empty;
        public string Mode { get; init; } = string.Empty;
        public string Caller { get; init; } = string.Empty;
        [Sensitive] public string? InaiCustFullName { get; init; }
        public string? InaiBankCity { get; init; }
        public long? OldInaiBnkCode { get; init; }
        public string? MandateFlag { get; init; }
        [Sensitive] public string? InaiVpa { get; init; }
        public string? InaiUpiStatus { get; init; }
        public string InaiNonMfMndtFlg { get; init; } = "N";
    }

    /// <summary>OUT parameters of SP_INFO_NONICICI_ACCT_INFO_EBA.</summary>
    public sealed class NonIciciAccountOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface INonIciciAccountRepository
    {
        Task<NonIciciAccountOutput> ExecuteAsync(NonIciciAccountParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class NonIciciAccountRepository : INonIciciAccountRepository
    {
        public const string ProcedureName = "SP_INFO_NONICICI_ACCT_INFO_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public NonIciciAccountRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<NonIciciAccountOutput> ExecuteAsync(NonIciciAccountParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_INAI_SERIAL_NO",           OracleDbType.Int64,    p.InaiSerialNo),
                ProcParam.In("V_INAI_BNK_CODE",            OracleDbType.Int64,    p.InaiBnkCode),
                ProcParam.In("V_INAI_BNK_ACCOUNT_NO",      OracleDbType.Varchar2, p.InaiBnkAccountNo, 50),
                ProcParam.In("V_INAI_BNK_BRANCH_NAME",     OracleDbType.Varchar2, p.InaiBnkBranchName, 150),
                ProcParam.In("V_INAI_TYPE",                OracleDbType.Varchar2, p.InaiType, 30),
                ProcParam.In("V_INAI_MICR_CD",             OracleDbType.Varchar2, p.InaiMicrCd, 20),
                ProcParam.In("V_INAI_DEFAULT_ACCOUNT_FLG", OracleDbType.Char,     p.InaiDefaultAccountFlg, 10),
                ProcParam.In("V_INAI_ACTIVE_FLG",          OracleDbType.Char,     p.InaiActiveFlg, 10),
                ProcParam.In("V_INAI_TYPE_OF_PROOF_MI",    OracleDbType.Varchar2, p.InaiTypeOfProofMi, 50),
                ProcParam.In("V_INAI_OTHER_REMARKS",       OracleDbType.Varchar2, p.InaiOtherRemarks, 500),
                ProcParam.In("V_INAI_ACC_TYP",             OracleDbType.Char,     p.InaiAccTyp, 10),
                ProcParam.In("V_INAI_IFSC_CD",             OracleDbType.Varchar2, p.InaiIfscCd, 20),
                ProcParam.In("V_INAI_ENTERED_BY",          OracleDbType.Varchar2, p.InaiEnteredBy, 50),
                ProcParam.In("V_INAI_MODIFIED_BY",         OracleDbType.Varchar2, p.InaiModifiedBy, 50),
                ProcParam.In("V_MODE",                     OracleDbType.Char,     p.Mode, 10),
                ProcParam.In("V_CALLER",                   OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.In("V_INAI_CUST_FULL_NAME",      OracleDbType.Varchar2, p.InaiCustFullName, 200),
                ProcParam.In("V_INAI_BANK_CITY",           OracleDbType.Varchar2, p.InaiBankCity, 100),
                ProcParam.In("V_OLD_INAI_BNK_CODE",        OracleDbType.Int64,    p.OldInaiBnkCode),
                ProcParam.In("V_MANDATE_FLAG",             OracleDbType.Varchar2, p.MandateFlag, 20),
                ProcParam.Out("V_SUCCESS_FLG",             OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",               OracleDbType.Varchar2, 4000),
                ProcParam.In("V_INAI_VPA",                 OracleDbType.Varchar2, p.InaiVpa, 150),
                ProcParam.In("V_INAI_UPI_STATUS",          OracleDbType.Varchar2, p.InaiUpiStatus, 30),
                ProcParam.In("V_INAI_NON_MF_MNDT_FLG",     OracleDbType.Varchar2, p.InaiNonMfMndtFlg, 20),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new NonIciciAccountOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
