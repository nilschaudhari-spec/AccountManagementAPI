using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class ClientDetailsParams
    {
        public long IcdSerialNo { get; init; }
        public string? IcdRskCtgry { get; init; }
        public string? IcdGstRegistered { get; init; }
        [Sensitive] public string? IcdGstin { get; init; }
        public string? IcdGstSpclExemption { get; init; }
        public string PageName { get; init; } = string.Empty;
        public string? IcdBrkgMdlFlg { get; init; }
    }

    /// <summary>OUT parameters of SP_ICD_INFO_CLIENT_DTLS_EBA.</summary>
    public sealed class ClientDetailsOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IClientDetailsRepository
    {
        Task<ClientDetailsOutput> ExecuteAsync(ClientDetailsParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class ClientDetailsRepository : IClientDetailsRepository
    {
        public const string ProcedureName = "SP_ICD_INFO_CLIENT_DTLS_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public ClientDetailsRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<ClientDetailsOutput> ExecuteAsync(ClientDetailsParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("v_icd_serial_no",          OracleDbType.Int64,    p.IcdSerialNo),
                ProcParam.In("v_icd_rsk_ctgry",          OracleDbType.Varchar2, p.IcdRskCtgry, 50),
                ProcParam.In("v_icd_gst_registered",     OracleDbType.Varchar2, p.IcdGstRegistered, 20),
                ProcParam.In("v_icd_gstin",              OracleDbType.Varchar2, p.IcdGstin, 30),
                ProcParam.In("v_icd_gst_spcl_exemption", OracleDbType.Varchar2, p.IcdGstSpclExemption, 50),
                ProcParam.In("v_page_name",              OracleDbType.Varchar2, p.PageName, 100),
                ProcParam.Out("v_success_flg",           OracleDbType.Char,     20),
                ProcParam.Out("v_error_msg",             OracleDbType.Varchar2, 4000),
                ProcParam.In("V_ICD_BRKG_MDL_FLG",       OracleDbType.Char,     p.IcdBrkgMdlFlg, 10),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["v_success_flg"] as string)?.Trim()));

            return new ClientDetailsOutput
            {
                SuccessFlag = (o["v_success_flg"] as string)?.Trim(),
                ErrorMsg = o["v_error_msg"] as string
            };
        }
    }
}
