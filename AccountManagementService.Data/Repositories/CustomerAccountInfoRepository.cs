using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class CustomerAccountInfoParams
    {
        public long IaiSerialNo { get; init; }
        public string? IaiType { get; init; }
        [Sensitive] public string? IaiBnkAccountNo { get; init; }
        [Sensitive] public string? IaiBnkCustomerId { get; init; }
        public string? IaiBnkBranchCd { get; init; }
        public string? IaiBnkAccountType { get; init; }
        public string? IaiBnkAccountExNewFlg { get; init; }
        public DateTime? IaiBnkAccountOpenDt { get; init; }
        public string? IaiIkitFlg { get; init; }
        public long? IaiBnkAccountStatus { get; init; }
        [Sensitive] public string? IaiMatchAccountNo { get; init; }
        public DateTime? IaiMatchAccountOpenDt { get; init; }
        public long? IaiMatchAccountStatus { get; init; }
        public string IaiEnteredBy { get; init; } = string.Empty;
        public string IaiModifiedBy { get; init; } = string.Empty;
        public string? DelFlag { get; init; }
        public string Caller { get; init; } = string.Empty;
        public string? MckrFlag { get; init; }
        public string? IaimRemark { get; init; }
        public string? IcadUpgrdSerialNo { get; init; }
        public string? IaiCpCode { get; init; }
        public long? IaiClassDownloadRunNo { get; init; }
        public string? IaiBnkAccountFlag { get; init; }
        public string? IaiBankType { get; init; }
    }

    /// <summary>OUT parameters of SP_IAI_INFO_ACCOUNT_INFO.</summary>
    public sealed class CustomerAccountInfoOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface ICustomerAccountInfoRepository
    {
        Task<CustomerAccountInfoOutput> ExecuteAsync(CustomerAccountInfoParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class CustomerAccountInfoRepository : ICustomerAccountInfoRepository
    {
        public const string ProcedureName = "SP_IAI_INFO_ACCOUNT_INFO";
        private readonly IStoredProcedureExecutor _executor;

        public CustomerAccountInfoRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<CustomerAccountInfoOutput> ExecuteAsync(CustomerAccountInfoParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("v_iai_serial_no",              OracleDbType.Int64,    p.IaiSerialNo),
                ProcParam.In("v_iai_type",                   OracleDbType.Varchar2, p.IaiType, 50),
                ProcParam.In("v_iai_bnk_account_no",         OracleDbType.Varchar2, p.IaiBnkAccountNo, 50),
                ProcParam.In("v_iai_bnk_customer_id",        OracleDbType.Varchar2, p.IaiBnkCustomerId, 50),
                ProcParam.In("v_iai_bnk_branch_cd",          OracleDbType.Varchar2, p.IaiBnkBranchCd, 50),
                ProcParam.In("v_iai_bnk_account_type",       OracleDbType.Varchar2, p.IaiBnkAccountType, 30),
                ProcParam.In("v_iai_bnk_account_ex_new_flg", OracleDbType.Char,     p.IaiBnkAccountExNewFlg, 10),
                ProcParam.In("v_iai_bnk_account_open_dt",    OracleDbType.Date,     p.IaiBnkAccountOpenDt?.Date),
                ProcParam.In("v_iai_ikit_flg",               OracleDbType.Char,     p.IaiIkitFlg, 10),
                ProcParam.In("v_iai_bnk_account_status",     OracleDbType.Int64,    p.IaiBnkAccountStatus),
                ProcParam.In("v_iai_match_account_no",       OracleDbType.Varchar2, p.IaiMatchAccountNo, 50),
                ProcParam.In("v_iai_match_account_open_dt",  OracleDbType.Date,     p.IaiMatchAccountOpenDt?.Date),
                ProcParam.In("v_iai_match_account_status",   OracleDbType.Int64,    p.IaiMatchAccountStatus),
                ProcParam.In("v_iai_entered_by",             OracleDbType.Varchar2, p.IaiEnteredBy, 50),
                ProcParam.In("v_iai_modified_by",            OracleDbType.Varchar2, p.IaiModifiedBy, 50),
                ProcParam.In("v_del_flag",                   OracleDbType.Char,     p.DelFlag, 10),
                ProcParam.In("V_CALLER",                     OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.Out("v_success_flg",               OracleDbType.Char,     20),
                ProcParam.Out("v_error_msg",                 OracleDbType.Varchar2, 4000),
                ProcParam.In("v_mckr_flag",                  OracleDbType.Char,     p.MckrFlag, 10),
                ProcParam.In("v_iaim_remark",                OracleDbType.Varchar2, p.IaimRemark, 500),
                ProcParam.In("V_ICAD_UPGRD_SERIAL_NO",       OracleDbType.Varchar2, p.IcadUpgrdSerialNo, 50),
                ProcParam.In("v_iai_cp_code",                OracleDbType.Varchar2, p.IaiCpCode, 50),
                ProcParam.In("V_IAI_CLASS_DOWNLOAD_RUN_NO",  OracleDbType.Int64,    p.IaiClassDownloadRunNo),
                ProcParam.In("V_IAI_BNK_ACCOUNT_FLAG",       OracleDbType.Varchar2, p.IaiBnkAccountFlag, 20),
                ProcParam.In("V_IAI_BANK_TYPE",              OracleDbType.Varchar2, p.IaiBankType, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["v_success_flg"] as string)?.Trim()));

            return new CustomerAccountInfoOutput
            {
                SuccessFlag = (o["v_success_flg"] as string)?.Trim(),
                ErrorMsg = o["v_error_msg"] as string
            };
        }
    }
}
