using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.KraDetails
{
    /// <summary>API response for SP_IKD_INFO_KRA_DTLS_EBA.</summary>
    public sealed class KraDetailsResult
    {
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IKraDetailsService
    {
        Task<KraDetailsResult> ProcessAsync(KraDetailsParams p, CancellationToken ct = default);
    }

    public sealed class KraDetailsService : IKraDetailsService
    {
        private readonly IKraDetailsRepository _repository;
        private readonly IAppLogger<KraDetailsService> _logger;

        public KraDetailsService(IKraDetailsRepository repository, IAppLogger<KraDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<KraDetailsResult> ProcessAsync(KraDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new KraDetailsResult
            {
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, KraDetailsRepository.ProcedureName)
            };
        }
    }
}
