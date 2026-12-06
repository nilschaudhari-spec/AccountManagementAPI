using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.Cersai
{
    /// <summary>API response for SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA.</summary>
    public sealed class CersaiReqDtlsResult
    {
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface ICersaiReqDtlsService
    {
        Task<CersaiReqDtlsResult> ProcessAsync(CersaiReqDtlsParams p, CancellationToken ct = default);
    }

    public sealed class CersaiReqDtlsService : ICersaiReqDtlsService
    {
        private readonly ICersaiReqDtlsRepository _repository;
        private readonly IAppLogger<CersaiReqDtlsService> _logger;

        public CersaiReqDtlsService(ICersaiReqDtlsRepository repository, IAppLogger<CersaiReqDtlsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<CersaiReqDtlsResult> ProcessAsync(CersaiReqDtlsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new CersaiReqDtlsResult
            {
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, CersaiReqDtlsRepository.ProcedureName)
            };
        }
    }
}
