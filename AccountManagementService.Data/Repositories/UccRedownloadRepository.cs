using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    /// <summary>Input for SP_UCC_REDOWNLOAD_PROCESS (same order/meaning as the procedure signature).</summary>
    public sealed record UccRedownloadParams(
        long SerialNumber,
        string Bse, string Nse, string Fno, string Cdx,
        string AtsBse, string AtsFno, string AtsNse,
        string All, string Mcx,
        string EnteredBy, string ModifiedBy,
        string EmailMobileChange);

    public interface IUccRedownloadRepository
    {
        /// <summary>Returns the procedure's v_error_msg OUT value (null/empty when none).</summary>
        Task<string?> ExecuteAsync(UccRedownloadParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class UccRedownloadRepository : IUccRedownloadRepository
    {
        public const string ProcedureName = "SP_UCC_REDOWNLOAD_PROCESS";
        private readonly IStoredProcedureExecutor _executor;

        public UccRedownloadRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<string?> ExecuteAsync(UccRedownloadParams p, CancellationToken ct = default)
        {
            var outputs = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("v_serial_number",       OracleDbType.Int64,    p.SerialNumber),
                ProcParam.In("v_bse",                 OracleDbType.Varchar2, p.Bse, 10),
                ProcParam.In("v_nse",                 OracleDbType.Varchar2, p.Nse, 10),
                ProcParam.In("v_fno",                 OracleDbType.Varchar2, p.Fno, 10),
                ProcParam.In("v_cdx",                 OracleDbType.Varchar2, p.Cdx, 10),
                ProcParam.In("v_ats_bse",             OracleDbType.Varchar2, p.AtsBse, 10),
                ProcParam.In("v_ats_fno",             OracleDbType.Varchar2, p.AtsFno, 10),
                ProcParam.In("v_ats_nse",             OracleDbType.Varchar2, p.AtsNse, 10),
                ProcParam.In("v_all",                 OracleDbType.Varchar2, p.All, 10),
                ProcParam.Out("v_error_msg",          OracleDbType.Varchar2, 4000),
                ProcParam.In("V_IUD_ENTERED_BY",      OracleDbType.Varchar2, p.EnteredBy, 50),
                ProcParam.In("V_IUD_MODIFIED_BY",     OracleDbType.Varchar2, p.ModifiedBy, 50),
                ProcParam.In("V_EMAIL_MOBILE_CHANGE", OracleDbType.Char,     p.EmailMobileChange, 1),
                ProcParam.In("v_MCX",                 OracleDbType.Varchar2, p.Mcx, 10),
            ], ct,
            // Commit only when the procedure reports no error (the procedure may also COMMIT itself).
            commitWhen: o => o["v_error_msg"] is not string m
                             || string.IsNullOrWhiteSpace(m)
                             || m.Trim().Equals("SUCCESS", StringComparison.OrdinalIgnoreCase));

            return outputs["v_error_msg"] as string;
        }
    }
}
