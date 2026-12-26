using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class NpsRegistrationParams
    {
        public long NpsSerialNo { get; init; }
        [Sensitive] public string? NpsFirstNameFn { get; init; }
        [Sensitive] public string? NpsMiddleNameFn { get; init; }
        [Sensitive] public string? NpsLastNameFn { get; init; }
        [Sensitive] public DateTime? NpsDobFn { get; init; }
        public decimal? NpsPercentageFn { get; init; }
        public string? NpsMinorFlagFn { get; init; }
        public string? NpsNomRelationshipFn { get; init; }
        [Sensitive] public string? NpsGuardianFirstNameFn { get; init; }
        [Sensitive] public string? NpsGuardianMiddleNameFn { get; init; }
        [Sensitive] public string? NpsGuardianLastNameFn { get; init; }
        [Sensitive] public string? NpsFirstNameSn { get; init; }
        [Sensitive] public string? NpsMiddleNameSn { get; init; }
        [Sensitive] public string? NpsLastNameSn { get; init; }
        [Sensitive] public DateTime? NpsDobSn { get; init; }
        public decimal? NpsPercentageSn { get; init; }
        public string? NpsMinorFlagSn { get; init; }
        public string? NpsNomRelationshipSn { get; init; }
        [Sensitive] public string? NpsGuardianFirstNameSn { get; init; }
        [Sensitive] public string? NpsGuardianMiddleNameSn { get; init; }
        [Sensitive] public string? NpsGuardianLastNameSn { get; init; }
        [Sensitive] public string? NpsFirstNameTn { get; init; }
        [Sensitive] public string? NpsMiddleNameTn { get; init; }
        [Sensitive] public string? NpsLastNameTn { get; init; }
        [Sensitive] public DateTime? NpsDobTn { get; init; }
        public decimal? NpsPercentageTn { get; init; }
        public string? NpsMinorFlagTn { get; init; }
        public string? NpsNomRelationshipTn { get; init; }
        [Sensitive] public string? NpsGuardianFirstNameTn { get; init; }
        [Sensitive] public string? NpsGuardianMiddleNameTn { get; init; }
        [Sensitive] public string? NpsGuardianLastNameTn { get; init; }
        public string? NpsStdCode { get; init; }
        public string? NpsIfscCode { get; init; }
        public string? NpsSmsAlert { get; init; }
        public long? NpsClientCategory { get; init; }
        [Sensitive] public string? NpsAppFatherFirstName { get; init; }
        [Sensitive] public string? NpsAppFatherMidName { get; init; }
        [Sensitive] public string? NpsAppFatherLastName { get; init; }
        public string NpsPageCalling { get; init; } = string.Empty;
        public string? NpsTierType { get; init; }
        [Sensitive] public string? NpsNomi1Addr1 { get; init; }
        [Sensitive] public string? NpsNomi1Addr2 { get; init; }
        [Sensitive] public string? NpsNomi1Addr3 { get; init; }
        public string? NpsNomi1CityCd { get; init; }
        public string? NpsNomi1StateCd { get; init; }
        public string? NpsNomi1CountryCd { get; init; }
        [Sensitive] public string? NpsNomi1Pin { get; init; }
        [Sensitive] public string? NpsNomi2Addr1 { get; init; }
        [Sensitive] public string? NpsNomi2Addr2 { get; init; }
        [Sensitive] public string? NpsNomi2Addr3 { get; init; }
        public string? NpsNomi2CityCd { get; init; }
        public string? NpsNomi2StateCd { get; init; }
        public string? NpsNomi2CountryCd { get; init; }
        [Sensitive] public string? NpsNomi2Pin { get; init; }
        [Sensitive] public string? NpsNomi3Addr1 { get; init; }
        [Sensitive] public string? NpsNomi3Addr2 { get; init; }
        [Sensitive] public string? NpsNomi3Addr3 { get; init; }
        public string? NpsNomi3CityCd { get; init; }
        public string? NpsNomi3StateCd { get; init; }
        public string? NpsNomi3CountryCd { get; init; }
        [Sensitive] public string? NpsNomi3Pin { get; init; }
        public string? NpsCustomerQualifcation { get; init; }
        [Sensitive] public string? NpsUpdateIp { get; init; }
        [Sensitive] public string? NpsAppMotherFirstName { get; init; }
        [Sensitive] public string? NpsAppMotherMiddleName { get; init; }
        [Sensitive] public string? NpsAppMotherLastName { get; init; }
        [Sensitive] public string? NpsAppMaidenFirstName { get; init; }
        [Sensitive] public string? NpsAppMaidenMiddleName { get; init; }
        [Sensitive] public string? NpsAppMaidenLastName { get; init; }
        [Sensitive] public string? NpsAppSpouseFirstName { get; init; }
        [Sensitive] public string? NpsAppSpouseMiddleName { get; init; }
        [Sensitive] public string? NpsAppSpouseLastName { get; init; }
        public string? NpsAppMaritalStatus { get; init; }
        public string? NpsAppAddressSubTypePmt { get; init; }
        public string? NpsAppAddressSubTypeCor { get; init; }
        [Sensitive] public string? NpsMobile { get; init; }
    }

    /// <summary>OUT parameters of SP_NPS_REG_UPD_DTLS_EBA.</summary>
    public sealed class NpsRegistrationOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface INpsRegistrationRepository
    {
        Task<NpsRegistrationOutput> ExecuteAsync(NpsRegistrationParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class NpsRegistrationRepository : INpsRegistrationRepository
    {
        public const string ProcedureName = "SP_NPS_REG_UPD_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public NpsRegistrationRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<NpsRegistrationOutput> ExecuteAsync(NpsRegistrationParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_NPS_SERIAL_NO",                OracleDbType.Int64,    p.NpsSerialNo),
                ProcParam.In("V_NPS_FIRST_NAME_FN",            OracleDbType.Varchar2, p.NpsFirstNameFn, 150),
                ProcParam.In("V_NPS_MIDDLE_NAME_FN",           OracleDbType.Varchar2, p.NpsMiddleNameFn, 150),
                ProcParam.In("V_NPS_LAST_NAME_FN",             OracleDbType.Varchar2, p.NpsLastNameFn, 150),
                ProcParam.In("V_NPS_DOB_FN",                   OracleDbType.Date,     p.NpsDobFn?.Date),
                ProcParam.In("V_NPS_PERCENTAGE_FN",            OracleDbType.Decimal,  p.NpsPercentageFn),
                ProcParam.In("V_NPS_MINOR_FLAG_FN",            OracleDbType.Char,     p.NpsMinorFlagFn, 10),
                ProcParam.In("V_NPS_NOM_RELATIONSHIP_FN",      OracleDbType.Varchar2, p.NpsNomRelationshipFn, 100),
                ProcParam.In("V_NPS_GUARDIAN_FIRST_NAME_FN",   OracleDbType.Varchar2, p.NpsGuardianFirstNameFn, 150),
                ProcParam.In("V_NPS_GUARDIAN_MIDDLE_NAME_FN",  OracleDbType.Varchar2, p.NpsGuardianMiddleNameFn, 150),
                ProcParam.In("V_NPS_GUARDIAN_LAST_NAME_FN",    OracleDbType.Varchar2, p.NpsGuardianLastNameFn, 150),
                ProcParam.In("V_NPS_FIRST_NAME_SN",            OracleDbType.Varchar2, p.NpsFirstNameSn, 150),
                ProcParam.In("V_NPS_MIDDLE_NAME_SN",           OracleDbType.Varchar2, p.NpsMiddleNameSn, 150),
                ProcParam.In("V_NPS_LAST_NAME_SN",             OracleDbType.Varchar2, p.NpsLastNameSn, 150),
                ProcParam.In("V_NPS_DOB_SN",                   OracleDbType.Date,     p.NpsDobSn?.Date),
                ProcParam.In("V_NPS_PERCENTAGE_SN",            OracleDbType.Decimal,  p.NpsPercentageSn),
                ProcParam.In("V_NPS_MINOR_FLAG_SN",            OracleDbType.Char,     p.NpsMinorFlagSn, 10),
                ProcParam.In("V_NPS_NOM_RELATIONSHIP_SN",      OracleDbType.Varchar2, p.NpsNomRelationshipSn, 100),
                ProcParam.In("V_NPS_GUARDIAN_FIRST_NAME_SN",   OracleDbType.Varchar2, p.NpsGuardianFirstNameSn, 150),
                ProcParam.In("V_NPS_GUARDIAN_MIDDLE_NAME_SN",  OracleDbType.Varchar2, p.NpsGuardianMiddleNameSn, 150),
                ProcParam.In("V_NPS_GUARDIAN_LAST_NAME_SN",    OracleDbType.Varchar2, p.NpsGuardianLastNameSn, 150),
                ProcParam.In("V_NPS_FIRST_NAME_TN",            OracleDbType.Varchar2, p.NpsFirstNameTn, 150),
                ProcParam.In("V_NPS_MIDDLE_NAME_TN",           OracleDbType.Varchar2, p.NpsMiddleNameTn, 150),
                ProcParam.In("V_NPS_LAST_NAME_TN",             OracleDbType.Varchar2, p.NpsLastNameTn, 150),
                ProcParam.In("V_NPS_DOB_TN",                   OracleDbType.Date,     p.NpsDobTn?.Date),
                ProcParam.In("V_NPS_PERCENTAGE_TN",            OracleDbType.Decimal,  p.NpsPercentageTn),
                ProcParam.In("V_NPS_MINOR_FLAG_TN",            OracleDbType.Char,     p.NpsMinorFlagTn, 10),
                ProcParam.In("V_NPS_NOM_RELATIONSHIP_TN",      OracleDbType.Varchar2, p.NpsNomRelationshipTn, 100),
                ProcParam.In("V_NPS_GUARDIAN_FIRST_NAME_TN",   OracleDbType.Varchar2, p.NpsGuardianFirstNameTn, 150),
                ProcParam.In("V_NPS_GUARDIAN_MIDDLE_NAME_TN",  OracleDbType.Varchar2, p.NpsGuardianMiddleNameTn, 150),
                ProcParam.In("V_NPS_GUARDIAN_LAST_NAME_TN",    OracleDbType.Varchar2, p.NpsGuardianLastNameTn, 150),
                ProcParam.In("V_NPS_STD_CODE",                 OracleDbType.Varchar2, p.NpsStdCode, 15),
                ProcParam.In("V_NPS_IFSC_CODE",                OracleDbType.Varchar2, p.NpsIfscCode, 20),
                ProcParam.In("V_NPS_SMS_ALERT",                OracleDbType.Varchar2, p.NpsSmsAlert, 20),
                ProcParam.In("V_NPS_CLIENT_CATEGORY",          OracleDbType.Int64,    p.NpsClientCategory),
                ProcParam.In("V_NPS_APP_FATHER_FIRST_NAME",    OracleDbType.Varchar2, p.NpsAppFatherFirstName, 150),
                ProcParam.In("V_NPS_APP_FATHER_MID_NAME",      OracleDbType.Varchar2, p.NpsAppFatherMidName, 150),
                ProcParam.In("V_NPS_APP_FATHER_LAST_NAME",     OracleDbType.Varchar2, p.NpsAppFatherLastName, 150),
                ProcParam.In("V_NPS_PAGECALLING",              OracleDbType.Varchar2, p.NpsPageCalling, 100),
                ProcParam.Out("V_NPS_SUCCESS_FLG",             OracleDbType.Varchar2, 20),
                ProcParam.Out("V_NPS_ERROR_MSG",               OracleDbType.Varchar2, 4000),
                ProcParam.In("V_NPS_TIER_TYPE",                OracleDbType.Varchar2, p.NpsTierType, 30),
                ProcParam.In("V_NPS_NOMI1_ADDR1",              OracleDbType.Varchar2, p.NpsNomi1Addr1, 200),
                ProcParam.In("V_NPS_NOMI1_ADDR2",              OracleDbType.Varchar2, p.NpsNomi1Addr2, 200),
                ProcParam.In("V_NPS_NOMI1_ADDR3",              OracleDbType.Varchar2, p.NpsNomi1Addr3, 200),
                ProcParam.In("V_NPS_NOMI1_CITY_CD",            OracleDbType.Varchar2, p.NpsNomi1CityCd, 50),
                ProcParam.In("V_NPS_NOMI1_STATE_CD",           OracleDbType.Varchar2, p.NpsNomi1StateCd, 50),
                ProcParam.In("V_NPS_NOMI1_COUNTRY_CD",         OracleDbType.Varchar2, p.NpsNomi1CountryCd, 50),
                ProcParam.In("V_NPS_NOMI1_PIN",                OracleDbType.Varchar2, p.NpsNomi1Pin, 20),
                ProcParam.In("V_NPS_NOMI2_ADDR1",              OracleDbType.Varchar2, p.NpsNomi2Addr1, 200),
                ProcParam.In("V_NPS_NOMI2_ADDR2",              OracleDbType.Varchar2, p.NpsNomi2Addr2, 200),
                ProcParam.In("V_NPS_NOMI2_ADDR3",              OracleDbType.Varchar2, p.NpsNomi2Addr3, 200),
                ProcParam.In("V_NPS_NOMI2_CITY_CD",            OracleDbType.Varchar2, p.NpsNomi2CityCd, 50),
                ProcParam.In("V_NPS_NOMI2_STATE_CD",           OracleDbType.Varchar2, p.NpsNomi2StateCd, 50),
                ProcParam.In("V_NPS_NOMI2_COUNTRY_CD",         OracleDbType.Varchar2, p.NpsNomi2CountryCd, 50),
                ProcParam.In("V_NPS_NOMI2_PIN",                OracleDbType.Varchar2, p.NpsNomi2Pin, 20),
                ProcParam.In("V_NPS_NOMI3_ADDR1",              OracleDbType.Varchar2, p.NpsNomi3Addr1, 200),
                ProcParam.In("V_NPS_NOMI3_ADDR2",              OracleDbType.Varchar2, p.NpsNomi3Addr2, 200),
                ProcParam.In("V_NPS_NOMI3_ADDR3",              OracleDbType.Varchar2, p.NpsNomi3Addr3, 200),
                ProcParam.In("V_NPS_NOMI3_CITY_CD",            OracleDbType.Varchar2, p.NpsNomi3CityCd, 50),
                ProcParam.In("V_NPS_NOMI3_STATE_CD",           OracleDbType.Varchar2, p.NpsNomi3StateCd, 50),
                ProcParam.In("V_NPS_NOMI3_COUNTRY_CD",         OracleDbType.Varchar2, p.NpsNomi3CountryCd, 50),
                ProcParam.In("V_NPS_NOMI3_PIN",                OracleDbType.Varchar2, p.NpsNomi3Pin, 20),
                ProcParam.In("V_NPS_CUSTOMER_QUALIFCATION",    OracleDbType.Varchar2, p.NpsCustomerQualifcation, 100),
                ProcParam.In("V_NPS_UPDATE_IP",                OracleDbType.Varchar2, p.NpsUpdateIp, 64),
                ProcParam.In("V_NPS_APP_MOTHER_FIRST_NAME",    OracleDbType.Varchar2, p.NpsAppMotherFirstName, 150),
                ProcParam.In("V_NPS_APP_MOTHER_MIDDLE_NAME",   OracleDbType.Varchar2, p.NpsAppMotherMiddleName, 150),
                ProcParam.In("V_NPS_APP_MOTHER_LAST_NAME",     OracleDbType.Varchar2, p.NpsAppMotherLastName, 150),
                ProcParam.In("V_NPS_APP_MAIDEN_FIRST_NAME",    OracleDbType.Varchar2, p.NpsAppMaidenFirstName, 150),
                ProcParam.In("V_NPS_APP_MAIDEN_MIDDLE_NAME",   OracleDbType.Varchar2, p.NpsAppMaidenMiddleName, 150),
                ProcParam.In("V_NPS_APP_MAIDEN_LAST_NAME",     OracleDbType.Varchar2, p.NpsAppMaidenLastName, 150),
                ProcParam.In("V_NPS_APP_SPOUSE_FIRST_NAME",    OracleDbType.Varchar2, p.NpsAppSpouseFirstName, 150),
                ProcParam.In("V_NPS_APP_SPOUSE_MIDDLE_NAME",   OracleDbType.Varchar2, p.NpsAppSpouseMiddleName, 150),
                ProcParam.In("V_NPS_APP_SPOUSE_LAST_NAME",     OracleDbType.Varchar2, p.NpsAppSpouseLastName, 150),
                ProcParam.In("V_NPS_APP_MARITAL_STATUS",       OracleDbType.Varchar2, p.NpsAppMaritalStatus, 50),
                ProcParam.In("V_NPS_APP_ADDRESS_SUB_TYPE_PMT", OracleDbType.Varchar2, p.NpsAppAddressSubTypePmt, 50),
                ProcParam.In("V_NPS_APP_ADDRESS_SUB_TYPE_COR", OracleDbType.Varchar2, p.NpsAppAddressSubTypeCor, 50),
                ProcParam.In("V_NPS_MOBILE",                   OracleDbType.Varchar2, p.NpsMobile, 30),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_NPS_SUCCESS_FLG"] as string)?.Trim()));

            return new NpsRegistrationOutput
            {
                SuccessFlag = (o["V_NPS_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_NPS_ERROR_MSG"] as string
            };
        }
    }
}
