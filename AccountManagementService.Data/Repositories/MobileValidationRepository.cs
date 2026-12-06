using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class MobileValidationParams
    {
        public long IadSerialNo { get; init; }
        public string IadAddressType { get; init; } = string.Empty;
        [Sensitive] public string? IadMobile { get; init; }
        public string? IadMobileRelation { get; init; }
        public string Caller { get; init; } = string.Empty;
        [Sensitive] public DateTime? IpdDob { get; init; }
        public string? IpdSex { get; init; }
        public string? MaritalStatusSpouse { get; init; }
    }

    /// <summary>OUT parameters of SP_IAD_MOBILE_VALIDATION.</summary>
    public sealed class MobileValidationOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
        public string? IsDummyMobile { get; init; }
    }

    public interface IMobileValidationRepository
    {
        Task<MobileValidationOutput> ExecuteAsync(MobileValidationParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class MobileValidationRepository : IMobileValidationRepository
    {
        public const string ProcedureName = "SP_IAD_MOBILE_VALIDATION";
        private readonly IStoredProcedureExecutor _executor;

        public MobileValidationRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<MobileValidationOutput> ExecuteAsync(MobileValidationParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IAD_SERIAL_NO",         OracleDbType.Int64,    p.IadSerialNo),
                ProcParam.In("V_IAD_ADDRESS_TYPE",      OracleDbType.Varchar2, p.IadAddressType, 50),
                ProcParam.In("V_IAD_MOBILE",            OracleDbType.Varchar2, p.IadMobile, 30),
                ProcParam.In("V_IAD_MOBILE_RELATION",   OracleDbType.Varchar2, p.IadMobileRelation, 50),
                ProcParam.In("V_CALLER",                OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.Out("V_SUCCESS_FLG",          OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",            OracleDbType.Varchar2, 4000),
                ProcParam.Out("V_ISDUMMY_MOBILE",       OracleDbType.Char,     20),
                ProcParam.In("V_IPD_DOB",               OracleDbType.Date,     p.IpdDob?.Date),
                ProcParam.In("V_IPD_SEX",               OracleDbType.Varchar2, p.IpdSex, 20),
                ProcParam.In("V_MARITAL_STATUS_SPOUSE", OracleDbType.Varchar2, p.MaritalStatusSpouse, 50),
            ], ct);

            return new MobileValidationOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string,
                IsDummyMobile = (o["V_ISDUMMY_MOBILE"] as string)?.Trim()
            };
        }
    }
}
