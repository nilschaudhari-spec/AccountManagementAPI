using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.MobileValidation
{
    /// <summary>API response for SP_IAD_MOBILE_VALIDATION.</summary>
    public sealed class MobileValidationResult
    {
        public long IadSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public bool IsDummyMobile { get; init; }
        public string? IsDummyMobileFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IMobileValidationService
    {
        Task<MobileValidationResult> ValidateAsync(MobileValidationParams p, CancellationToken ct = default);
    }

    public sealed class MobileValidationService : IMobileValidationService
    {
        private readonly IMobileValidationRepository _repository;
        private readonly IAppLogger<MobileValidationService> _logger;

        public MobileValidationService(IMobileValidationRepository repository, IAppLogger<MobileValidationService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<MobileValidationResult> ValidateAsync(MobileValidationParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);
            var isDummy = OracleFlagParser.IsAffirmative(o.IsDummyMobile);

            return new MobileValidationResult
            {
                IadSerialNo = p.IadSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                IsDummyMobile = isDummy,
                IsDummyMobileFlag = o.IsDummyMobile,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, MobileValidationRepository.ProcedureName)
            };
        }
    }
}
