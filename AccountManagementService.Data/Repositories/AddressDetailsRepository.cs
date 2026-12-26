using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class AddressDetailsParams
    {
        public long IadSerialNo { get; init; }
        public string IadAddressType { get; init; } = string.Empty;
        [Sensitive] public string? IadAddress1 { get; init; }
        [Sensitive] public string? IadAddress2 { get; init; }
        [Sensitive] public string? IadAddress3 { get; init; }
        [Sensitive] public string? IadAddress4 { get; init; }
        public string? IadCityCd { get; init; }
        public string? IadStateCd { get; init; }
        public string? IadCountryCd { get; init; }
        [Sensitive] public string? IadPin { get; init; }
        [Sensitive] public string? IadTelRes { get; init; }
        [Sensitive] public string? IadTelOff { get; init; }
        [Sensitive] public string? IadMobile { get; init; }
        public string? IadMailAddressFlg { get; init; }
        public string IadEnteredBy { get; init; } = string.Empty;
        public string IadModifiedBy { get; init; } = string.Empty;
        public string? DelFlag { get; init; }
        public long? IadJhAlias { get; init; }
        public string IadPageName { get; init; } = string.Empty;
        [Sensitive] public string? IadUpdateIp { get; init; }
        public string? IadUpdateChannel { get; init; }
        public string? IadTelOffIsd { get; init; }
        public string? IadTelOffStd { get; init; }
        public string? IadTelResIsd { get; init; }
        public string? IadTelResStd { get; init; }
        public string? IadMobileIsd { get; init; }
        public string? IadMobileRelation { get; init; }
        public string? IadRmPreferredLocPin { get; init; }
        public string? IadAddressSubType { get; init; }
    }

    /// <summary>OUT parameters of SP_IAD_INFO_ADDRESS_DTLS_EBA.</summary>
    public sealed class AddressDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IAddressDetailsRepository
    {
        Task<AddressDetailsOutput> ExecuteAsync(AddressDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class AddressDetailsRepository : IAddressDetailsRepository
    {
        public const string ProcedureName = "SP_IAD_INFO_ADDRESS_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public AddressDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<AddressDetailsOutput> ExecuteAsync(AddressDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IAD_SERIAL_NO",            OracleDbType.Int64,    p.IadSerialNo),
                ProcParam.In("V_IAD_ADDRESS_TYPE",         OracleDbType.Varchar2, p.IadAddressType, 50),
                ProcParam.In("V_IAD_ADDRESS_1",            OracleDbType.Varchar2, p.IadAddress1, 200),
                ProcParam.In("V_IAD_ADDRESS_2",            OracleDbType.Varchar2, p.IadAddress2, 200),
                ProcParam.In("V_IAD_ADDRESS_3",            OracleDbType.Varchar2, p.IadAddress3, 200),
                ProcParam.In("V_IAD_ADDRESS_4",            OracleDbType.Varchar2, p.IadAddress4, 200),
                ProcParam.In("V_IAD_CITY_CD",              OracleDbType.Varchar2, p.IadCityCd, 50),
                ProcParam.In("V_IAD_STATE_CD",             OracleDbType.Varchar2, p.IadStateCd, 50),
                ProcParam.In("V_IAD_COUNTRY_CD",           OracleDbType.Varchar2, p.IadCountryCd, 50),
                ProcParam.In("V_IAD_PIN",                  OracleDbType.Varchar2, p.IadPin, 20),
                ProcParam.In("V_IAD_TEL_RES",              OracleDbType.Varchar2, p.IadTelRes, 30),
                ProcParam.In("V_IAD_TEL_OFF",              OracleDbType.Varchar2, p.IadTelOff, 30),
                ProcParam.In("V_IAD_MOBILE",               OracleDbType.Varchar2, p.IadMobile, 30),
                ProcParam.In("V_IAD_MAIL_ADDRESS_FLG",     OracleDbType.Char,     p.IadMailAddressFlg, 10),
                ProcParam.In("V_IAD_ENTERED_BY",           OracleDbType.Varchar2, p.IadEnteredBy, 50),
                ProcParam.In("V_IAD_MODIFIED_BY",          OracleDbType.Varchar2, p.IadModifiedBy, 50),
                ProcParam.In("V_DEL_FLAG",                 OracleDbType.Char,     p.DelFlag, 10),
                ProcParam.In("V_IAD_JH_ALIAS",             OracleDbType.Int64,    p.IadJhAlias),
                ProcParam.In("V_IAD_PAGE_NAME",            OracleDbType.Varchar2, p.IadPageName, 100),
                ProcParam.Out("V_SUCCESS_FLG",             OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",               OracleDbType.Varchar2, 4000),
                ProcParam.In("V_IAD_UPDATE_IP",            OracleDbType.Varchar2, p.IadUpdateIp, 64),
                ProcParam.In("V_IAD_UPDATE_CHANNEL",       OracleDbType.Varchar2, p.IadUpdateChannel, 50),
                ProcParam.In("V_IAD_TEL_OFF_ISD",          OracleDbType.Varchar2, p.IadTelOffIsd, 15),
                ProcParam.In("V_IAD_TEL_OFF_STD",          OracleDbType.Varchar2, p.IadTelOffStd, 15),
                ProcParam.In("V_IAD_TEL_RES_ISD",          OracleDbType.Varchar2, p.IadTelResIsd, 15),
                ProcParam.In("V_IAD_TEL_RES_STD",          OracleDbType.Varchar2, p.IadTelResStd, 15),
                ProcParam.In("V_IAD_MOBILE_ISD",           OracleDbType.Varchar2, p.IadMobileIsd, 15),
                ProcParam.In("V_IAD_MOBILE_RELATION",      OracleDbType.Varchar2, p.IadMobileRelation, 50),
                ProcParam.In("V_IAD_RM_PREFERRED_LOC_PIN", OracleDbType.Varchar2, p.IadRmPreferredLocPin, 20),
                ProcParam.In("V_IAD_ADDRESS_SUB_TYPE",     OracleDbType.Varchar2, p.IadAddressSubType, 50),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new AddressDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
