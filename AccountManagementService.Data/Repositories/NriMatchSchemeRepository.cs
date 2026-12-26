using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class NriMatchSchemeParams
    {
        public long IcdSerialNo { get; init; }
        public string IcdNriCategoryType { get; init; } = string.Empty;
        public long? IcdNriBaseScheme { get; init; }
        public long IcdNriCurrentScheme { get; init; }
        public string IcdEnteredBy { get; init; } = string.Empty;
        public string IcdModifiedBy { get; init; } = string.Empty;
        public string? DelFlag { get; init; }
    }

    /// <summary>OUT parameters of SP_ICD_UPDATE_NRIMATCHSCHEME.</summary>
    public sealed class NriMatchSchemeOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface INriMatchSchemeRepository
    {
        Task<NriMatchSchemeOutput> ExecuteAsync(NriMatchSchemeParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class NriMatchSchemeRepository : INriMatchSchemeRepository
    {
        public const string ProcedureName = "SP_ICD_UPDATE_NRIMATCHSCHEME";
        private readonly IStoredProcedureExecutor _executor;

        public NriMatchSchemeRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<NriMatchSchemeOutput> ExecuteAsync(NriMatchSchemeParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("v_icd_serial_no",          OracleDbType.Int64,    p.IcdSerialNo),
                ProcParam.In("v_icd_nri_category_type",  OracleDbType.Varchar2, p.IcdNriCategoryType, 50),
                ProcParam.In("v_icd_nri_base_scheme",    OracleDbType.Int64,    p.IcdNriBaseScheme),
                ProcParam.In("v_icd_nri_current_scheme", OracleDbType.Int64,    p.IcdNriCurrentScheme),
                ProcParam.In("v_icd_entered_by",         OracleDbType.Varchar2, p.IcdEnteredBy, 50),
                ProcParam.In("v_icd_modified_by",        OracleDbType.Varchar2, p.IcdModifiedBy, 50),
                ProcParam.In("v_del_flag",               OracleDbType.Char,     p.DelFlag, 10),
                ProcParam.Out("v_success_flg",           OracleDbType.Char,     20),
                ProcParam.Out("v_error_msg",             OracleDbType.Varchar2, 4000),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["v_success_flg"] as string)?.Trim()));

            return new NriMatchSchemeOutput
            {
                SuccessFlag = (o["v_success_flg"] as string)?.Trim(),
                ErrorMsg = o["v_error_msg"] as string
            };
        }
    }
}
