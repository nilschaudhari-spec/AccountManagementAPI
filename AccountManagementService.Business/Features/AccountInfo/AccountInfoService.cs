using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.AccountInfo
{
    /// <summary>API response for SP_IAI_INFO_ACCOUNT_INFO_EBA.</summary>
    public sealed class AccountInfoResult
    {
        public long IaiSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IAccountInfoService
    {
        Task<AccountInfoResult> ProcessAsync(AccountInfoParams p, CancellationToken ct = default);
    }

    public sealed class AccountInfoService : IAccountInfoService
    {
        private readonly IAccountInfoRepository _repository;
        private readonly IAppLogger<AccountInfoService> _logger;

        public AccountInfoService(IAccountInfoRepository repository, IAppLogger<AccountInfoService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<AccountInfoResult> ProcessAsync(AccountInfoParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new AccountInfoResult
            {
                IaiSerialNo = p.IaiSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, AccountInfoRepository.ProcedureName)
            };
        }
    }
}
