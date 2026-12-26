using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class OnlineProductUpgradeParams
    {
        public long UsrCategory { get; init; }
        [Sensitive] public string MatchAccount { get; init; } = string.Empty;
        public string EqFlg { get; init; } = "N";
        public string MfFlg { get; init; } = "N";
        public string FnoFlg { get; init; } = "N";
        public string CommFlg { get; init; } = "N";
        public string PosFlg { get; init; } = "N";
        public string IpoFlg { get; init; } = "N";
        public string InsFlg { get; init; } = "N";
        public string LoansFlg { get; init; } = "N";
        public string CdxFlg { get; init; } = "N";
        public string FiFlg { get; init; } = "N";
        public string NpsFlg { get; init; } = "N";
    }

    /// <summary>OUT parameters of SP_ONLINE_PRODUCT_UPGRADE.</summary>
    public sealed class OnlineProductUpgradeOutput
    {
        public long? NewUsrCategory { get; init; }
        public string? StatusFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IOnlineProductUpgradeRepository
    {
        Task<OnlineProductUpgradeOutput> ExecuteAsync(OnlineProductUpgradeParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class OnlineProductUpgradeRepository : IOnlineProductUpgradeRepository
    {
        public const string ProcedureName = "SP_ONLINE_PRODUCT_UPGRADE";
        private readonly IStoredProcedureExecutor _executor;

        public OnlineProductUpgradeRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<OnlineProductUpgradeOutput> ExecuteAsync(OnlineProductUpgradeParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("P_USR_Category",      OracleDbType.Int64,    p.UsrCategory),
                ProcParam.In("P_MATCH_ACCOUNT",     OracleDbType.Varchar2, p.MatchAccount, 50),
                ProcParam.In("P_EQ_Flg",            OracleDbType.Char,     p.EqFlg, 10),
                ProcParam.In("P_MF_Flg",            OracleDbType.Char,     p.MfFlg, 10),
                ProcParam.In("P_FNO_Flg",           OracleDbType.Char,     p.FnoFlg, 10),
                ProcParam.In("P_COMM_Flg",          OracleDbType.Char,     p.CommFlg, 10),
                ProcParam.In("P_POS_Flg",           OracleDbType.Char,     p.PosFlg, 10),
                ProcParam.In("P_IPO_Flg",           OracleDbType.Char,     p.IpoFlg, 10),
                ProcParam.In("P_INS_Flg",           OracleDbType.Char,     p.InsFlg, 10),
                ProcParam.In("P_LOANS_Flg",         OracleDbType.Char,     p.LoansFlg, 10),
                ProcParam.In("P_CDX_Flg",           OracleDbType.Char,     p.CdxFlg, 10),
                ProcParam.In("P_FI_Flg",            OracleDbType.Char,     p.FiFlg, 10),
                ProcParam.Out("P_NEW_USR_CATEGORY", OracleDbType.Decimal),
                ProcParam.Out("P_STATUS_Flg",       OracleDbType.Varchar2, 50),
                ProcParam.Out("P_ERROR_Message",    OracleDbType.Varchar2, 4000),
                ProcParam.In("P_NPS_Flg",           OracleDbType.Char,     p.NpsFlg, 10),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["P_STATUS_Flg"] as string)?.Trim()));

            var rawCategory = o["P_NEW_USR_CATEGORY"];
            return new OnlineProductUpgradeOutput
            {
                NewUsrCategory = rawCategory is null ? null : Convert.ToInt64(rawCategory, System.Globalization.CultureInfo.InvariantCulture),
                StatusFlag = (o["P_STATUS_Flg"] as string)?.Trim(),
                ErrorMessage = o["P_ERROR_Message"] as string
            };
        }
    }
}
