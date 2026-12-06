using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed record AccountRecord(
        long AccountId,
        [property: Sensitive] string HolderName,
        [property: Sensitive] decimal Balance,
        string Status,
        DateTime CreatedAt);

    public interface IAccountRepository
    {
        Task<AccountRecord?> GetAccountAsync(long accountId, CancellationToken ct = default);
        Task<long> CreateAccountAsync(string holderName, decimal openingBalance, CancellationToken ct = default);
    }

    /// <summary>
    /// Example repository calling Oracle packaged procedures.
    /// Replace procedure names / parameters with your real package (see /database/01_sample_package.sql).
    /// </summary>
    [NoLog]
    public sealed class AccountRepository : IAccountRepository
    {
        public const string GetAccountProc = "PKG_ACCOUNT.GET_ACCOUNT";
        public const string CreateAccountProc = "PKG_ACCOUNT.CREATE_ACCOUNT";

        private readonly IStoredProcedureExecutor _executor;

        public AccountRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<AccountRecord?> GetAccountAsync(long accountId, CancellationToken ct = default)
        {
            var rows = await _executor.QueryAsync(
                GetAccountProc,
                [
                    ProcParam.In("p_account_id", OracleDbType.Int64, accountId),
                    ProcParam.RefCursorOut("p_result")
                ],
                r => new AccountRecord(
                    r.GetInt64(r.GetOrdinal("ACCOUNT_ID")),
                    r.GetString(r.GetOrdinal("HOLDER_NAME")),
                    r.GetDecimal(r.GetOrdinal("BALANCE")),
                    r.GetString(r.GetOrdinal("STATUS")),
                    r.GetDateTime(r.GetOrdinal("CREATED_AT"))),
                ct);

            return rows.FirstOrDefault();
        }

        public async Task<long> CreateAccountAsync(string holderName, decimal openingBalance, CancellationToken ct = default)
        {
            var outputs = await _executor.ExecuteAsync(
                CreateAccountProc,
                [
                    ProcParam.In("p_holder_name", OracleDbType.Varchar2, holderName, 100),
                    ProcParam.In("p_opening_balance", OracleDbType.Decimal, openingBalance),
                    ProcParam.Out("p_account_id", OracleDbType.Int64)
                ],
                ct);

            return Convert.ToInt64(outputs["p_account_id"]);
        }
    }
}
