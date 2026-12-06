using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class NameDobParams
    {
        public long SerialNo { get; init; }
        [Sensitive] public string? MatchAcc { get; init; }
        [Sensitive] public string? PanNo { get; init; }
        public string Caller { get; init; } = string.Empty;
    }

    /// <summary>OUT parameters of SP_GET_NAME_DOB.</summary>
    public sealed class NameDobOutput
    {
        [Sensitive] public string? Name { get; init; }
        [Sensitive] public string? Dob { get; init; }
        public string? ErrorMsg { get; init; }
        public string? SuccessFlag { get; init; }
    }

    public interface INameDobRepository
    {
        Task<NameDobOutput> ExecuteAsync(NameDobParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class NameDobRepository : INameDobRepository
    {
        public const string ProcedureName = "SP_GET_NAME_DOB";
        private readonly IStoredProcedureExecutor _executor;

        public NameDobRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<NameDobOutput> ExecuteAsync(NameDobParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_SERIAL_NO",   OracleDbType.Int64,    p.SerialNo),
                ProcParam.In("V_MATCHACC",    OracleDbType.Varchar2, p.MatchAcc, 100),
                ProcParam.In("V_PAN_NO",      OracleDbType.Varchar2, p.PanNo, 20),
                ProcParam.In("V_CALLER",      OracleDbType.Varchar2, p.Caller, 100),
                ProcParam.Out("V_NAME",        OracleDbType.Varchar2, 500),
                ProcParam.Out("V_DOB",         OracleDbType.Varchar2, 50),
                ProcParam.Out("V_ERROR_MSG",   OracleDbType.Varchar2, 4000),
                ProcParam.Out("V_SUCCESS_FLG", OracleDbType.Varchar2, 20),
            ], ct);   // read-only lookup: no commit

            return new NameDobOutput
            {
                Name = o["V_NAME"] as string,
                Dob = o["V_DOB"] as string,
                ErrorMsg = o["V_ERROR_MSG"] as string,
                SuccessFlag = o["V_SUCCESS_FLG"] as string
            };
        }
    }
}
