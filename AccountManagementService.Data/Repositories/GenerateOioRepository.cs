using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class GenerateOioParams
    {
        public string? IfaCode { get; init; }
        public string? IcdCustType { get; init; }
        [Sensitive] public string IcdPanNo { get; init; } = string.Empty;
        public string? IpdSex { get; init; }
        [Sensitive] public DateTime? IpdDob { get; init; }
        public string? IpdTitle { get; init; }
        [Sensitive] public string? IpdFirstName { get; init; }
        [Sensitive] public string? IpdMiddleName { get; init; }
        [Sensitive] public string? IpdLastName { get; init; }
        [Sensitive] public string? IadCorAddress1 { get; init; }
        [Sensitive] public string? IadCorAddress2 { get; init; }
        [Sensitive] public string? IadCorAddress3 { get; init; }
        [Sensitive] public string? IadPemtAddress1 { get; init; }
        [Sensitive] public string? IadPemtAddress2 { get; init; }
        [Sensitive] public string? IadPemtAddress3 { get; init; }
        public string? IadCityCd { get; init; }
        public string? IadStateCd { get; init; }
        public string? IadCountryCd { get; init; }
        [Sensitive] public string? IadPin { get; init; }
        [Sensitive] public string? IadUpdateIp { get; init; }
        [Sensitive] public string? IpdEmail { get; init; }
        [Sensitive] public string? IadMobile { get; init; }
        public string? IcdOccCd { get; init; }
        public string? IcdIncomeCatCd { get; init; }
        public string? CallerId { get; init; }
        public string CallerPage { get; init; } = string.Empty;
        [Sensitive] public string? UserId { get; init; }
        [Sensitive] public string? Password { get; init; }
        public string? ExistingCust { get; init; }
        public string? IadMobileRelation { get; init; }
        public string? IpdEmailRelation { get; init; }
        public string? MrfTaxStatus { get; init; }
    }

    /// <summary>OUT parameters of SP_GENERATE_OIO_FOR_SITE_EBA.</summary>
    public sealed class GenerateOioOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IGenerateOioRepository
    {
        Task<GenerateOioOutput> ExecuteAsync(GenerateOioParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class GenerateOioRepository : IGenerateOioRepository
    {
        public const string ProcedureName = "SP_GENERATE_OIO_FOR_SITE_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public GenerateOioRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<GenerateOioOutput> ExecuteAsync(GenerateOioParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IFA_CODE",           OracleDbType.Varchar2, p.IfaCode, 50),
                ProcParam.In("V_ICD_CUST_TYPE",      OracleDbType.Varchar2, p.IcdCustType, 30),
                ProcParam.In("V_ICD_PAN_NO",         OracleDbType.Varchar2, p.IcdPanNo, 20),
                ProcParam.In("V_IPD_SEX",            OracleDbType.Varchar2, p.IpdSex, 20),
                ProcParam.In("V_IPD_DOB",            OracleDbType.Date,     p.IpdDob?.Date),
                ProcParam.In("V_IPD_TITLE",          OracleDbType.Varchar2, p.IpdTitle, 30),
                ProcParam.In("V_IPD_FIRST_NAME",     OracleDbType.Varchar2, p.IpdFirstName, 150),
                ProcParam.In("V_IPD_MIDDLE_NAME",    OracleDbType.Varchar2, p.IpdMiddleName, 150),
                ProcParam.In("V_IPD_LAST_NAME",      OracleDbType.Varchar2, p.IpdLastName, 150),
                ProcParam.In("V_IAD_COR_ADDRESS_1",  OracleDbType.Varchar2, p.IadCorAddress1, 200),
                ProcParam.In("V_IAD_COR_ADDRESS_2",  OracleDbType.Varchar2, p.IadCorAddress2, 200),
                ProcParam.In("V_IAD_COR_ADDRESS_3",  OracleDbType.Varchar2, p.IadCorAddress3, 200),
                ProcParam.In("V_IAD_PEMT_ADDRESS_1", OracleDbType.Varchar2, p.IadPemtAddress1, 200),
                ProcParam.In("V_IAD_PEMT_ADDRESS_2", OracleDbType.Varchar2, p.IadPemtAddress2, 200),
                ProcParam.In("V_IAD_PEMT_ADDRESS_3", OracleDbType.Varchar2, p.IadPemtAddress3, 200),
                ProcParam.In("V_IAD_CITY_CD",        OracleDbType.Varchar2, p.IadCityCd, 50),
                ProcParam.In("V_IAD_STATE_CD",       OracleDbType.Varchar2, p.IadStateCd, 50),
                ProcParam.In("V_IAD_COUNTRY_CD",     OracleDbType.Varchar2, p.IadCountryCd, 50),
                ProcParam.In("V_IAD_PIN",            OracleDbType.Varchar2, p.IadPin, 20),
                ProcParam.In("V_IAD_UPDATE_IP",      OracleDbType.Varchar2, p.IadUpdateIp, 64),
                ProcParam.In("V_IPD_EMAIL",          OracleDbType.Varchar2, p.IpdEmail, 200),
                ProcParam.In("V_IAD_MOBILE",         OracleDbType.Varchar2, p.IadMobile, 30),
                ProcParam.In("V_ICD_OCC_CD",         OracleDbType.Varchar2, p.IcdOccCd, 50),
                ProcParam.In("V_ICD_INCOME_CAT_CD",  OracleDbType.Varchar2, p.IcdIncomeCatCd, 50),
                ProcParam.In("V_CALLER_ID",          OracleDbType.Varchar2, p.CallerId, 50),
                ProcParam.Out("V_SUCCESS_FLG",       OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",         OracleDbType.Varchar2, 4000),
                ProcParam.In("V_CALLER_PAGE",        OracleDbType.Varchar2, p.CallerPage, 100),
                ProcParam.In("V_USERID",             OracleDbType.Varchar2, p.UserId, 100),
                ProcParam.In("V_PASSWORD",           OracleDbType.Varchar2, p.Password, 128),
                ProcParam.In("V_EXISTINGCUST",       OracleDbType.Varchar2, p.ExistingCust, 20),
                ProcParam.In("V_IAD_MOBILE_RELATION", OracleDbType.Varchar2, p.IadMobileRelation, 50),
                ProcParam.In("V_IPD_EMAIL_RELATION", OracleDbType.Varchar2, p.IpdEmailRelation, 50),
                ProcParam.In("V_MRF_TAX_STATUS",     OracleDbType.Varchar2, p.MrfTaxStatus, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new GenerateOioOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
