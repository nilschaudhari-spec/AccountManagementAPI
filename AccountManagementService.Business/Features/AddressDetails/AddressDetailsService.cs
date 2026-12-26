using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.AddressDetails
{
    /// <summary>API response for SP_IAD_INFO_ADDRESS_DTLS_EBA.</summary>
    public sealed class AddressDetailsResult
    {
        public long IadSerialNo { get; init; }
        public string IadAddressType { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IAddressDetailsService
    {
        Task<AddressDetailsResult> ProcessAsync(AddressDetailsParams p, CancellationToken ct = default);
    }

    public sealed class AddressDetailsService : IAddressDetailsService
    {
        private readonly IAddressDetailsRepository _repository;
        private readonly IAppLogger<AddressDetailsService> _logger;

        public AddressDetailsService(IAddressDetailsRepository repository, IAppLogger<AddressDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<AddressDetailsResult> ProcessAsync(AddressDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new AddressDetailsResult
            {
                IadSerialNo = p.IadSerialNo,
                IadAddressType = p.IadAddressType,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, AddressDetailsRepository.ProcedureName)
            };
        }
    }
}
