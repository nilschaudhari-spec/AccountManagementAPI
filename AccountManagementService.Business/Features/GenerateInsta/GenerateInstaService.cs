using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.GenerateInsta
{
    /// <summary>API response for SP_GENERATE_INSTA_FOR_SITE.</summary>
    public sealed class GenerateInstaResult
    {
        public string? FormNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IGenerateInstaService
    {
        Task<GenerateInstaResult> GenerateAsync(GenerateInstaParams p, CancellationToken ct = default);
    }

    public sealed class GenerateInstaService : IGenerateInstaService
    {
        private readonly IGenerateInstaRepository _repository;
        private readonly IAppLogger<GenerateInstaService> _logger;

        public GenerateInstaService(IGenerateInstaRepository repository, IAppLogger<GenerateInstaService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<GenerateInstaResult> GenerateAsync(GenerateInstaParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new GenerateInstaResult
            {
                FormNo = p.FormNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, GenerateInstaRepository.ProcedureName)
            };
        }
    }
}
