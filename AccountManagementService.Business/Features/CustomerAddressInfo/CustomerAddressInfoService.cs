using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.CustomerAddressInfo
{
    /// <summary>API response for SP_IAD_INFO_ADDRESS_DTLS.</summary>
    public sealed class CustomerAddressInfoResult
    {
        public long IadSerialNo { get; init; }
        public string IadAddressType { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface ICustomerAddressInfoService
    {
        Task<CustomerAddressInfoResult> ProcessAsync(CustomerAddressInfoParams p, CancellationToken ct = default);
    }

    public sealed class CustomerAddressInfoService : ICustomerAddressInfoService
    {
        private readonly ICustomerAddressInfoRepository _repository;
        private readonly IAppLogger<CustomerAddressInfoService> _logger;

        public CustomerAddressInfoService(ICustomerAddressInfoRepository repository, IAppLogger<CustomerAddressInfoService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<CustomerAddressInfoResult> ProcessAsync(CustomerAddressInfoParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new CustomerAddressInfoResult
            {
                IadSerialNo = p.IadSerialNo,
                IadAddressType = p.IadAddressType,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, CustomerAddressInfoRepository.ProcedureName)
            };
        }
    }
}
