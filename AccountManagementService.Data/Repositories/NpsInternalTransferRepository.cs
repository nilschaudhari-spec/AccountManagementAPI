using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class NpsInternalTransferParams
    {
        public long NpsSourceSerialNo { get; init; }
        public long NpsDestSerialNo { get; init; }
        [Sensitive] public string NpsSourcePan { get; init; } = string.Empty;
        public string NpsPageCalling { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_NPS_INT_TRN_EBA.</summary>
    public sealed class NpsInternalTransferOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface INpsInternalTransferRepository
    {
        Task<NpsInternalTransferOutput> ExecuteAsync(NpsInternalTransferParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class NpsInternalTransferRepository : INpsInternalTransferRepository
    {
        public const string ProcedureName = "SP_NPS_INT_TRN_EBA";
        private readonly IStoredProcedureExecutor _executor;

        public NpsInternalTransferRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<NpsInternalTransferOutput> ExecuteAsync(NpsInternalTransferParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_NPS_SOURCE_SERIAL_NO", OracleDbType.Int64,    p.NpsSourceSerialNo),
                ProcParam.In("V_NPS_DEST_SERIAL_NO",   OracleDbType.Int64,    p.NpsDestSerialNo),
                ProcParam.In("V_NPS_SOURCE_PAN",       OracleDbType.Varchar2, p.NpsSourcePan, 20),
                ProcParam.In("V_NPS_PAGECALLING",      OracleDbType.Varchar2, p.NpsPageCalling, 100),
                ProcParam.Out("V_NPS_SUCCESS_FLG",     OracleDbType.Varchar2, 20),
                ProcParam.Out("V_NPS_ERROR_MSG",       OracleDbType.Varchar2, 4000),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_NPS_SUCCESS_FLG"] as string)?.Trim()));

            return new NpsInternalTransferOutput
            {
                SuccessFlag = (o["V_NPS_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_NPS_ERROR_MSG"] as string
            };
        }
    }
}
