using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.NonIciciAccount
{
    /// <summary>API response for SP_INFO_NONICICI_ACCT_INFO_EBA.</summary>
    public sealed class NonIciciAccountResult
    {
        public long InaiSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface INonIciciAccountService
    {
        Task<NonIciciAccountResult> ProcessAsync(NonIciciAccountParams p, CancellationToken ct = default);
    }

    public sealed class NonIciciAccountService : INonIciciAccountService
    {
        private readonly INonIciciAccountRepository _repository;
        private readonly IAppLogger<NonIciciAccountService> _logger;

        public NonIciciAccountService(INonIciciAccountRepository repository, IAppLogger<NonIciciAccountService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<NonIciciAccountResult> ProcessAsync(NonIciciAccountParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new NonIciciAccountResult
            {
                InaiSerialNo = p.InaiSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, NonIciciAccountRepository.ProcedureName)
            };
        }
    }
}
