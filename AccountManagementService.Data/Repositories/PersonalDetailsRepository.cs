using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class PersonalDetailsParams
    {
        public long IpdSerialNo { get; init; }
        public string? IpdType { get; init; }
        public string? IpdTitle { get; init; }
        [Sensitive] public string? IpdFirstName { get; init; }
        [Sensitive] public string? IpdMiddleName { get; init; }
        [Sensitive] public string? IpdLastName { get; init; }
        [Sensitive] public DateTime? IpdDob { get; init; }
        public string? IpdSex { get; init; }
        public string? IpdMinorFlg { get; init; }
        [Sensitive] public string? IpdEmail { get; init; }
        [Sensitive] public string? IpdEmail2 { get; init; }
        public string? IpdCountryBirth { get; init; }
        public string? IpdNationality { get; init; }
        public string IpdEnteredBy { get; init; } = string.Empty;
        public string IpdModifiedBy { get; init; } = string.Empty;
        public string? DelFlag { get; init; }
        public string? IpdDesignation { get; init; }
        public string? IpdAuthorizedPersonCd { get; init; }
        public string? IpdRelation { get; init; }
        [Sensitive] public string? IpdUserId { get; init; }
        public long? IpdJhAlias { get; init; }
        public string PageCalling { get; init; } = string.Empty;
        [Sensitive] public string? IpdUpdateIp { get; init; }
        public string? IpdUpdateChannel { get; init; }
        public string? IpdPoliticalConnet { get; init; }
        public string? IpdUsPerson { get; init; }
        public string? IpdTaxFilingCountry1 { get; init; }
        [Sensitive] public string? IpdTaxFilingCountryTin1 { get; init; }
        public string? IpdFatcaClientsForm { get; init; }
        public DateTime? IpdFatcaClntFrmRecdDt { get; init; }
        public DateTime? IpdFatcaDeclrnAccptDt { get; init; }
        public string? IpdTaxFilingCountry2 { get; init; }
        [Sensitive] public string? IpdTaxFilingCountryTin2 { get; init; }
        [Sensitive] public string? IpdPlaceOfBirth { get; init; }
        public string? IpdFatcaSourceOfWealth { get; init; }
        public string? IpdFatcaNatureOfBusiness { get; init; }
        [Sensitive] public string? IpdFatcaIpAddress { get; init; }
        public string? IpdEmailRelation { get; init; }
    }

    /// <summary>OUT parameters of SP_IPD_INFO_PERSONAL_DTLS_EBA.</summary>
    public sealed class PersonalDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IPersonalDetailsRepository
    {
        Task<PersonalDetailsOutput> ExecuteAsync(PersonalDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class PersonalDetailsRepository : IPersonalDetailsRepository
    {
        public const string ProcedureName = "SP_IPD_INFO_PERSONAL_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public PersonalDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<PersonalDetailsOutput> ExecuteAsync(PersonalDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IPD_SERIAL_NO",                OracleDbType.Int64,    p.IpdSerialNo),
                ProcParam.In("V_IPD_TYPE",                     OracleDbType.Varchar2, p.IpdType, 50),
                ProcParam.In("V_IPD_TITLE",                    OracleDbType.Varchar2, p.IpdTitle, 30),
                ProcParam.In("V_IPD_FIRST_NAME",               OracleDbType.Varchar2, p.IpdFirstName, 150),
                ProcParam.In("V_IPD_MIDDLE_NAME",              OracleDbType.Varchar2, p.IpdMiddleName, 150),
                ProcParam.In("V_IPD_LAST_NAME",                OracleDbType.Varchar2, p.IpdLastName, 150),
                ProcParam.In("V_IPD_DOB",                      OracleDbType.Date,     p.IpdDob?.Date),
                ProcParam.In("V_IPD_SEX",                      OracleDbType.Char,     p.IpdSex, 10),
                ProcParam.In("V_IPD_MINOR_FLG",                OracleDbType.Char,     p.IpdMinorFlg, 10),
                ProcParam.In("V_IPD_EMAIL",                    OracleDbType.Varchar2, p.IpdEmail, 200),
                ProcParam.In("V_IPD_EMAIL2",                   OracleDbType.Varchar2, p.IpdEmail2, 200),
                ProcParam.In("V_IPD_COUNTRY_BIRTH",            OracleDbType.Varchar2, p.IpdCountryBirth, 100),
                ProcParam.In("V_IPD_NATIONALITY",              OracleDbType.Varchar2, p.IpdNationality, 100),
                ProcParam.In("V_IPD_ENTERED_BY",               OracleDbType.Varchar2, p.IpdEnteredBy, 50),
                ProcParam.In("V_IPD_MODIFIED_BY",              OracleDbType.Varchar2, p.IpdModifiedBy, 50),
                ProcParam.In("V_DEL_FLAG",                     OracleDbType.Char,     p.DelFlag, 10),
                ProcParam.In("V_IPD_DESIGNATION",              OracleDbType.Varchar2, p.IpdDesignation, 100),
                ProcParam.In("V_IPD_AUTHORIZED_PERSON_CD",     OracleDbType.Varchar2, p.IpdAuthorizedPersonCd, 50),
                ProcParam.In("V_IPD_RELATION",                 OracleDbType.Varchar2, p.IpdRelation, 50),
                ProcParam.In("V_IPD_USER_ID",                  OracleDbType.Varchar2, p.IpdUserId, 50),
                ProcParam.In("V_IPD_JH_ALIAS",                 OracleDbType.Int64,    p.IpdJhAlias),
                ProcParam.In("V_PAGECALLING",                  OracleDbType.Varchar2, p.PageCalling, 100),
                ProcParam.Out("V_SUCCESS_FLG",                 OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",                   OracleDbType.Varchar2, 4000),
                ProcParam.In("V_IPD_UPDATE_IP",                OracleDbType.Varchar2, p.IpdUpdateIp, 64),
                ProcParam.In("V_IPD_UPDATE_CHANNEL",           OracleDbType.Varchar2, p.IpdUpdateChannel, 50),
                ProcParam.In("V_IPD_POLITICAL_CONNET",         OracleDbType.Varchar2, p.IpdPoliticalConnet, 50),
                ProcParam.In("V_IPD_US_PERSON",                OracleDbType.Char,     p.IpdUsPerson, 10),
                ProcParam.In("V_IPD_TAX_FILING_COUNTRY1",      OracleDbType.Varchar2, p.IpdTaxFilingCountry1, 100),
                ProcParam.In("V_IPD_TAX_FILING_COUNTRY_TIN1",  OracleDbType.Varchar2, p.IpdTaxFilingCountryTin1, 100),
                ProcParam.In("V_IPD_FATCA_CLIENTS_FORM",       OracleDbType.Varchar2, p.IpdFatcaClientsForm, 100),
                ProcParam.In("V_IPD_FATCA_CLNT_FRM_RECD_DT",   OracleDbType.Date,     p.IpdFatcaClntFrmRecdDt?.Date),
                ProcParam.In("V_IPD_FATCA_DECLRN_ACCPT_DT",    OracleDbType.Date,     p.IpdFatcaDeclrnAccptDt?.Date),
                ProcParam.In("V_IPD_TAX_FILING_COUNTRY2",      OracleDbType.Varchar2, p.IpdTaxFilingCountry2, 100),
                ProcParam.In("V_IPD_TAX_FILING_COUNTRY_TIN2",  OracleDbType.Varchar2, p.IpdTaxFilingCountryTin2, 100),
                ProcParam.In("V_IPD_PLACE_OF_BIRTH",           OracleDbType.Varchar2, p.IpdPlaceOfBirth, 150),
                ProcParam.In("V_IPD_FATCA_SOURCE_OF_WEALTH",   OracleDbType.Varchar2, p.IpdFatcaSourceOfWealth, 150),
                ProcParam.In("V_IPD_FATCA_NATURE_OF_BUSINESS", OracleDbType.Varchar2, p.IpdFatcaNatureOfBusiness, 150),
                ProcParam.In("V_IPD_FATCA_IP_ADDRESS",         OracleDbType.Varchar2, p.IpdFatcaIpAddress, 64),
                ProcParam.In("V_IPD_EMAIL_RELATION",           OracleDbType.Varchar2, p.IpdEmailRelation, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new PersonalDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
