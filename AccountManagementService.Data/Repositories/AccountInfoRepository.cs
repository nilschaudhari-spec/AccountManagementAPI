using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class AccountInfoParams
    {
        public long IaiSerialNo { get; init; }
        public string? IaiType { get; init; }
        [Sensitive] public string? IaiBnkAccountNo { get; init; }
        [Sensitive] public string? IaiMatchAccountNo { get; init; }
        public DateTime? IaiMatchAccountOpenDt { get; init; }
        public long? IaiMatchAccountStatus { get; init; }
        public string IaiEnteredBy { get; init; } = string.Empty;
        public string Caller { get; init; } = string.Empty;
        public string? IaiBnkBranchCd { get; init; }
        public string? IaiBnkAccountType { get; init; }
        public DateTime? IaiBnkAccountOpenDt { get; init; }
        public string? IaiBnkAccountFlag { get; init; }
    }

    /// <summary>OUT parameters of SP_IAI_INFO_ACCOUNT_INFO_EBA.</summary>
    public sealed class AccountInfoOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IAccountInfoRepository
    {
        Task<AccountInfoOutput> ExecuteAsync(AccountInfoParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class AccountInfoRepository : IAccountInfoRepository
    {
        public const string ProcedureName = "SP_IAI_INFO_ACCOUNT_INFO_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public AccountInfoRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<AccountInfoOutput> ExecuteAsync(AccountInfoParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IAI_SERIAL_NO",             OracleDbType.Int64,    p.IaiSerialNo),
                ProcParam.In("V_IAI_TYPE",                  OracleDbType.Varchar2, p.IaiType, 50),
                ProcParam.In("V_IAI_BNK_ACCOUNT_NO",        OracleDbType.Varchar2, p.IaiBnkAccountNo, 50),
                ProcParam.In("V_IAI_MATCH_ACCOUNT_NO",      OracleDbType.Varchar2, p.IaiMatchAccountNo, 50),
                ProcParam.In("V_IAI_MATCH_ACCOUNT_OPEN_DT", OracleDbType.Date,     p.IaiMatchAccountOpenDt?.Date),
                ProcParam.In("V_IAI_MATCH_ACCOUNT_STATUS",  OracleDbType.Int64,    p.IaiMatchAccountStatus),
                ProcParam.In("V_IAI_ENTERED_BY",            OracleDbType.Varchar2, p.IaiEnteredBy, 50),
                ProcParam.In("V_CALLER",                    OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.In("V_IAI_BNK_BRANCH_CD",         OracleDbType.Varchar2, p.IaiBnkBranchCd, 50),
                ProcParam.In("V_IAI_BNK_ACCOUNT_TYPE",      OracleDbType.Varchar2, p.IaiBnkAccountType, 30),
                ProcParam.In("V_IAI_BNK_ACCOUNT_OPEN_DT",   OracleDbType.Date,     p.IaiBnkAccountOpenDt?.Date),
                ProcParam.Out("V_SUCCESS_FLG",              OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",                OracleDbType.Varchar2, 4000),
                ProcParam.In("V_IAI_BNK_ACCOUNT_FLAG",      OracleDbType.Varchar2, p.IaiBnkAccountFlag, 20),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new AccountInfoOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
