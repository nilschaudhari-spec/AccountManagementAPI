using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.FnoCdxValidation
{
    /// <summary>API response for SP_FNO_CDX_VALIDATIONS.</summary>
    public sealed class FnoCdxValidationResult
    {
        public string ValidationType { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public bool IsValidated { get; init; }
        public string? ValidationFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IFnoCdxValidationService
    {
        Task<FnoCdxValidationResult> ValidateAsync(FnoCdxValidationParams p, CancellationToken ct = default);
    }

    public sealed class FnoCdxValidationService : IFnoCdxValidationService
    {
        private readonly IFnoCdxValidationRepository _repository;
        private readonly IAppLogger<FnoCdxValidationService> _logger;

        public FnoCdxValidationService(IFnoCdxValidationRepository repository, IAppLogger<FnoCdxValidationService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<FnoCdxValidationResult> ValidateAsync(FnoCdxValidationParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);
            var isValidated = OracleFlagParser.IsAffirmative(o.ValidationFlag);

            return new FnoCdxValidationResult
            {
                ValidationType = p.ValidationType,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                IsValidated = isValidated,
                ValidationFlag = o.ValidationFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, FnoCdxValidationRepository.ProcedureName)
            };
        }
    }
}
