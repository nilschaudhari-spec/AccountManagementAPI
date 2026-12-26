using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.CustomerAccountInfo
{
    /// <summary>API response for SP_IAI_INFO_ACCOUNT_INFO.</summary>
    public sealed class CustomerAccountInfoResult
    {
        public long IaiSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface ICustomerAccountInfoService
    {
        Task<CustomerAccountInfoResult> ProcessAsync(CustomerAccountInfoParams p, CancellationToken ct = default);
    }

    public sealed class CustomerAccountInfoService : ICustomerAccountInfoService
    {
        private readonly ICustomerAccountInfoRepository _repository;
        private readonly IAppLogger<CustomerAccountInfoService> _logger;

        public CustomerAccountInfoService(ICustomerAccountInfoRepository repository, IAppLogger<CustomerAccountInfoService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<CustomerAccountInfoResult> ProcessAsync(CustomerAccountInfoParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new CustomerAccountInfoResult
            {
                IaiSerialNo = p.IaiSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, CustomerAccountInfoRepository.ProcedureName)
            };
        }
    }
}
