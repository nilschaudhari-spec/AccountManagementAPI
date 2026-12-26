using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class SelfHelpRekycParams
    {
        public long SerialNo { get; init; }
        [Sensitive] public string PanNo { get; init; } = string.Empty;
        public string Caller { get; init; } = string.Empty;
        [Sensitive] public string? UidaiAddress { get; init; }
        public string? City { get; init; }
        public string? State { get; init; }
        public string? Country { get; init; }
        [Sensitive] public string? Pincode { get; init; }
        [Sensitive] public string? Email { get; init; }
        public string? EmailRelation { get; init; }
        [Sensitive] public string? Mobile { get; init; }
        public string? MobileRelation { get; init; }
        [Sensitive] public string? UpdateIp { get; init; }
        public string? EmModEsignedFor { get; init; }
        public DateTime? EmModEsignedDt { get; init; }
        public string? MaritialStatus { get; init; }
        [Sensitive] public string? AadharLast4Dgt { get; init; }
    }

    /// <summary>OUT parameters of SP_SELFHELP_REKYC_EBA.</summary>
    public sealed class SelfHelpRekycOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
        public string? VerifiedFlag { get; init; }
    }

    public interface ISelfHelpRekycRepository
    {
        Task<SelfHelpRekycOutput> ExecuteAsync(SelfHelpRekycParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class SelfHelpRekycRepository : ISelfHelpRekycRepository
    {
        public const string ProcedureName = "SP_SELFHELP_REKYC_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public SelfHelpRekycRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<SelfHelpRekycOutput> ExecuteAsync(SelfHelpRekycParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_SERIAL_NO",          OracleDbType.Int64,    p.SerialNo),
                ProcParam.In("V_PAN_NO",             OracleDbType.Varchar2, p.PanNo, 20),
                ProcParam.In("V_CALLER",             OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.In("V_UIDAI_ADDRESS",      OracleDbType.Varchar2, p.UidaiAddress, 500),
                ProcParam.In("V_CITY",               OracleDbType.Varchar2, p.City, 100),
                ProcParam.In("V_STATE",              OracleDbType.Varchar2, p.State, 100),
                ProcParam.In("V_COUNTRY",            OracleDbType.Varchar2, p.Country, 100),
                ProcParam.In("V_PINCODE",            OracleDbType.Varchar2, p.Pincode, 20),
                ProcParam.In("V_EMAIL",              OracleDbType.Varchar2, p.Email, 200),
                ProcParam.In("V_EMAIL_RELATION",     OracleDbType.Varchar2, p.EmailRelation, 50),
                ProcParam.In("V_MOBILE",             OracleDbType.Varchar2, p.Mobile, 30),
                ProcParam.In("V_MOBILE_RELATION",    OracleDbType.Varchar2, p.MobileRelation, 50),
                ProcParam.In("V_UPDATE_IP",          OracleDbType.Varchar2, p.UpdateIp, 64),
                ProcParam.In("V_EM_MOD_ESIGNED_FOR", OracleDbType.Varchar2, p.EmModEsignedFor, 50),
                ProcParam.In("V_EM_MOD_ESIGNED_DT",  OracleDbType.Date,     p.EmModEsignedDt),
                ProcParam.In("V_MARITIAL_STATUS",    OracleDbType.Varchar2, p.MaritialStatus, 50),
                ProcParam.In("V_AADHAR_LAST_4DGT",   OracleDbType.Varchar2, p.AadharLast4Dgt, 10),
                ProcParam.Out("V_SUCCESS_FLG",       OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",         OracleDbType.Varchar2, 4000),
                ProcParam.Out("V_VERIFIED_FLG",      OracleDbType.Varchar2, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new SelfHelpRekycOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string,
                VerifiedFlag = (o["V_VERIFIED_FLG"] as string)?.Trim()
            };
        }
    }
}
