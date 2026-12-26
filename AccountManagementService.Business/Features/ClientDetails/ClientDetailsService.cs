using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.ClientDetails
{
    /// <summary>API response for SP_ICD_INFO_CLIENT_DTLS_EBA.</summary>
    public sealed class ClientDetailsResult
    {
        public long IcdSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IClientDetailsService
    {
        Task<ClientDetailsResult> ProcessAsync(ClientDetailsParams p, CancellationToken ct = default);
    }

    public sealed class ClientDetailsService : IClientDetailsService
    {
        private readonly IClientDetailsRepository _repository;
        private readonly IAppLogger<ClientDetailsService> _logger;

        public ClientDetailsService(IClientDetailsRepository repository, IAppLogger<ClientDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ClientDetailsResult> ProcessAsync(ClientDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new ClientDetailsResult
            {
                IcdSerialNo = p.IcdSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, ClientDetailsRepository.ProcedureName)
            };
        }
    }
}
