using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class FnoCdxValidationParams
    {
        [Sensitive] public string MatchAccountNo { get; init; } = string.Empty;
        public string Caller { get; init; } = string.Empty;
        public string TobeEnableFlg { get; init; } = string.Empty;
        public string ValidationType { get; init; } = string.Empty;
        public string EnteredBy { get; init; } = string.Empty;
        public string ModifiedBy { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_FNO_CDX_VALIDATIONS.</summary>
    public sealed class FnoCdxValidationOutput
    {
        public string? ValidationFlag { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IFnoCdxValidationRepository
    {
        Task<FnoCdxValidationOutput> ExecuteAsync(FnoCdxValidationParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class FnoCdxValidationRepository : IFnoCdxValidationRepository
    {
        public const string ProcedureName = "SP_FNO_CDX_VALIDATIONS";
        private readonly IStoredProcedureExecutor _executor;

        public FnoCdxValidationRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<FnoCdxValidationOutput> ExecuteAsync(FnoCdxValidationParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_MATCH_ACCOUNT_NO", OracleDbType.Varchar2, p.MatchAccountNo, 50),
                ProcParam.In("V_CALLER",           OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.In("V_TOBE_ENABLE_FLG",  OracleDbType.Varchar2, p.TobeEnableFlg, 20),
                ProcParam.In("V_VALIDATION_TYPE",  OracleDbType.Varchar2, p.ValidationType, 50),
                ProcParam.Out("V_VALIDATION_FLAG", OracleDbType.Char,     20),
                ProcParam.Out("V_SUCCESS_FLG",     OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",       OracleDbType.Varchar2, 4000),
                ProcParam.In("V_ENTERED_BY",       OracleDbType.Varchar2, p.EnteredBy, 50),
                ProcParam.In("V_MODIFIED_BY",      OracleDbType.Varchar2, p.ModifiedBy, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new FnoCdxValidationOutput
            {
                ValidationFlag = (o["V_VALIDATION_FLAG"] as string)?.Trim(),
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
