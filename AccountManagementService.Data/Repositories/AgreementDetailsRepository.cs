using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class AgreementDetailsParams
    {
        public long IeadSerialNo { get; init; }
        public string IeadAgreementCd { get; init; } = string.Empty;
        public DateTime? IeadAgreementDt { get; init; }
        public string? IeadRemarks { get; init; }
        public string IeadEnteredBy { get; init; } = string.Empty;
        public string IeadModifiedBy { get; init; } = string.Empty;
        public string? IeadActiveFlag { get; init; }
        public string Caller { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_IEAD_EBA.</summary>
    public sealed class AgreementDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IAgreementDetailsRepository
    {
        Task<AgreementDetailsOutput> ExecuteAsync(AgreementDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class AgreementDetailsRepository : IAgreementDetailsRepository
    {
        public const string ProcedureName = "SP_IEAD_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public AgreementDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<AgreementDetailsOutput> ExecuteAsync(AgreementDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IEAD_SERIAL_NO",    OracleDbType.Int64,    p.IeadSerialNo),
                ProcParam.In("V_IEAD_AGREEMENT_CD", OracleDbType.Varchar2, p.IeadAgreementCd, 50),
                ProcParam.In("V_IEAD_AGREEMENT_DT", OracleDbType.Date,     p.IeadAgreementDt?.Date),
                ProcParam.In("V_IEAD_REMARKS",      OracleDbType.Varchar2, p.IeadRemarks, 500),
                ProcParam.In("V_IEAD_ENTERED_BY",   OracleDbType.Varchar2, p.IeadEnteredBy, 50),
                ProcParam.In("V_IEAD_MODIFIED_BY",  OracleDbType.Varchar2, p.IeadModifiedBy, 50),
                ProcParam.In("V_IEAD_ACTIVE_FLAG",  OracleDbType.Char,     p.IeadActiveFlag, 10),
                ProcParam.Out("V_SUCCESS_FLG",      OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",        OracleDbType.Varchar2, 4000),
                ProcParam.In("V_CALLER",            OracleDbType.Varchar2, p.Caller, 100),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new AgreementDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
