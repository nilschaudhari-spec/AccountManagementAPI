using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.GenerateOio
{
    /// <summary>API response for SP_GENERATE_OIO_FOR_SITE_EBA.</summary>
    public sealed class GenerateOioResult
    {
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IGenerateOioService
    {
        Task<GenerateOioResult> GenerateAsync(GenerateOioParams p, CancellationToken ct = default);
    }

    public sealed class GenerateOioService : IGenerateOioService
    {
        private readonly IGenerateOioRepository _repository;
        private readonly IAppLogger<GenerateOioService> _logger;

        public GenerateOioService(IGenerateOioRepository repository, IAppLogger<GenerateOioService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<GenerateOioResult> GenerateAsync(GenerateOioParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new GenerateOioResult
            {
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, GenerateOioRepository.ProcedureName)
            };
        }
    }
}
