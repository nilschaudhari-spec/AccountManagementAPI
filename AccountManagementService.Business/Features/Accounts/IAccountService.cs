using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.Accounts
{
    public interface IAccountService
    {
        Task<AccountRecord> GetAsync(long accountId, CancellationToken ct = default);
        Task<long> CreateAsync(string holderName, decimal openingBalance, CancellationToken ct = default);
    }

    public sealed class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        public AccountService(IAccountRepository repository) => _repository = repository;

        public async Task<AccountRecord> GetAsync(long accountId, CancellationToken ct = default)
            => await _repository.GetAccountAsync(accountId, ct)
               ?? throw new KeyNotFoundException("Account not found.");

        public Task<long> CreateAsync(string holderName, decimal openingBalance, CancellationToken ct = default)
            => _repository.CreateAccountAsync(holderName.Trim(), openingBalance, ct);
    }
}
