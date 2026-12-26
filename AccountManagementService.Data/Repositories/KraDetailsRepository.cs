using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class KraDetailsParams
    {
        [Sensitive] public string IkdPanNo { get; init; } = string.Empty;
        public string? IkdStatus { get; init; }
        public DateTime? IkdStatusDtInKra { get; init; }
        public string? IkdRejectionRemark { get; init; }
        public string? IkdDumpType { get; init; }
        public DateTime? IkdDownloadDt { get; init; }
        public string IkdInsertedBy { get; init; } = string.Empty;
        public string IkdModifyBy { get; init; } = string.Empty;
        public long? IkdKraProvider { get; init; }
        public string AppCallerName { get; init; } = string.Empty;
        [Sensitive] public string? IkdToken { get; init; }
        public DateTime? IkdTokenDate { get; init; }
        public string? IkdWebsvcStatusCode { get; init; }
        public DateTime? IkdWebsvcStatusDate { get; init; }
        public string IkdStatusUpdateBy { get; init; } = string.Empty;
        public DateTime? IkdWebsvcKraDate { get; init; }
        public long? IkdKycMode { get; init; }
        public string? IkdIpvFlag { get; init; }
        public DateTime? IkdCvlkraAppEntryDt { get; init; }
        public DateTime? IkdCvlkraAppModDt { get; init; }
        public string? IkdCvlkraAppUpdtStatus { get; init; }
        public string? IkdCvlkraAppHldDactRmk { get; init; }
        public string? IkdCvlkraAppUpdtRmks { get; init; }
        public string? IkdCvlkraAppStatusDelta { get; init; }
        public string? IkdCvlkraAppUboFlag { get; init; }
        public string? IkdCvlkraAppResStatus { get; init; }
        [Sensitive] public string? IkdCvlkraAppEmail { get; init; }
        [Sensitive] public string? IkdCvlkraAppMobile { get; init; }
        public string? IkdCvlkraAppCorrAddPrf { get; init; }
        public string? IkdCvlkraAppPerAddPrf { get; init; }
    }

    /// <summary>OUT parameters of SP_IKD_INFO_KRA_DTLS_EBA.</summary>
    public sealed class KraDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IKraDetailsRepository
    {
        Task<KraDetailsOutput> ExecuteAsync(KraDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class KraDetailsRepository : IKraDetailsRepository
    {
        public const string ProcedureName = "SP_IKD_INFO_KRA_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public KraDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<KraDetailsOutput> ExecuteAsync(KraDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_IKD_PAN_NO",                   OracleDbType.Varchar2, p.IkdPanNo, 20),
                ProcParam.In("V_IKD_STATUS",                   OracleDbType.Varchar2, p.IkdStatus, 50),
                ProcParam.In("V_IKD_STATUS_DT_IN_KRA",         OracleDbType.Date,     p.IkdStatusDtInKra),
                ProcParam.In("V_IKD_REJECTION_REMARK",         OracleDbType.Varchar2, p.IkdRejectionRemark, 500),
                ProcParam.In("V_IKD_DUMP_TYPE",                OracleDbType.Char,     p.IkdDumpType, 10),
                ProcParam.In("V_IKD_DOWNLOAD_DT",              OracleDbType.Date,     p.IkdDownloadDt),
                ProcParam.In("V_IKD_INSERTED_BY",              OracleDbType.Varchar2, p.IkdInsertedBy, 50),
                ProcParam.In("V_IKD_MODIFY_BY",                OracleDbType.Varchar2, p.IkdModifyBy, 50),
                ProcParam.In("V_IKD_KRA_PROVIDER",             OracleDbType.Int64,    p.IkdKraProvider),
                ProcParam.In("V_APP_CALLER_NAME",              OracleDbType.Varchar2, p.AppCallerName, 100),
                ProcParam.Out("V_SUCCESS_FLG",                 OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",                   OracleDbType.Varchar2, 4000),
                ProcParam.In("V_IKD_TOKEN",                    OracleDbType.Varchar2, p.IkdToken, 200),
                ProcParam.In("V_IKD_TOKEN_DATE",               OracleDbType.Date,     p.IkdTokenDate),
                ProcParam.In("V_IKD_WEBSVC_STATUS_CODE",       OracleDbType.Varchar2, p.IkdWebsvcStatusCode, 50),
                ProcParam.In("V_IKD_WEBSVC_STATUS_DATE",       OracleDbType.Date,     p.IkdWebsvcStatusDate),
                ProcParam.In("V_IKD_STATUS_UPDATE_BY",         OracleDbType.Varchar2, p.IkdStatusUpdateBy, 50),
                ProcParam.In("V_IKD_WEBSVC_KRA_DATE",          OracleDbType.Date,     p.IkdWebsvcKraDate),
                ProcParam.In("V_IKD_KYC_MODE",                 OracleDbType.Int64,    p.IkdKycMode),
                ProcParam.In("V_IKD_IPV_FLAG",                 OracleDbType.Varchar2, p.IkdIpvFlag, 20),
                ProcParam.In("V_IKD_CVLKRA_APP_ENTRYDT",       OracleDbType.Date,     p.IkdCvlkraAppEntryDt),
                ProcParam.In("V_IKD_CVLKRA_APP_MODDT",         OracleDbType.Date,     p.IkdCvlkraAppModDt),
                ProcParam.In("V_IKD_CVLKRA_APP_UPDT_STATUS",   OracleDbType.Varchar2, p.IkdCvlkraAppUpdtStatus, 50),
                ProcParam.In("V_IKD_CVLKRA_APP_HLD_DACT_RMK",  OracleDbType.Varchar2, p.IkdCvlkraAppHldDactRmk, 500),
                ProcParam.In("V_IKD_CVLKRA_APP_UPDT_RMKS",     OracleDbType.Varchar2, p.IkdCvlkraAppUpdtRmks, 500),
                ProcParam.In("V_IKD_CVLKRA_APP_STATUS_DELTA",  OracleDbType.Varchar2, p.IkdCvlkraAppStatusDelta, 50),
                ProcParam.In("V_IKD_CVLKRA_APP_UBO_FLAG",      OracleDbType.Varchar2, p.IkdCvlkraAppUboFlag, 20),
                ProcParam.In("V_IKD_CVLKRA_APP_RES_STATUS",    OracleDbType.Varchar2, p.IkdCvlkraAppResStatus, 50),
                ProcParam.In("V_IKD_CVLKRA_APP_EMAIL",         OracleDbType.Varchar2, p.IkdCvlkraAppEmail, 200),
                ProcParam.In("V_IKD_CVLKRA_APP_MOBILE",        OracleDbType.Varchar2, p.IkdCvlkraAppMobile, 30),
                ProcParam.In("V_IKD_CVLKRA_APP_CORR_ADD_PRF",  OracleDbType.Varchar2, p.IkdCvlkraAppCorrAddPrf, 100),
                ProcParam.In("V_IKD_CVLKRA_APP_PER_ADD_PRF",   OracleDbType.Varchar2, p.IkdCvlkraAppPerAddPrf, 100),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new KraDetailsOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
