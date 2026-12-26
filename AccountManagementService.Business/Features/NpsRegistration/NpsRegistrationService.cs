using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.NpsRegistration
{
    /// <summary>API response for SP_NPS_REG_UPD_DTLS_EBA.</summary>
    public sealed class NpsRegistrationResult
    {
        public long NpsSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface INpsRegistrationService
    {
        Task<NpsRegistrationResult> ProcessAsync(NpsRegistrationParams p, CancellationToken ct = default);
    }

    public sealed class NpsRegistrationService : INpsRegistrationService
    {
        private readonly INpsRegistrationRepository _repository;
        private readonly IAppLogger<NpsRegistrationService> _logger;

        public NpsRegistrationService(INpsRegistrationRepository repository, IAppLogger<NpsRegistrationService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<NpsRegistrationResult> ProcessAsync(NpsRegistrationParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new NpsRegistrationResult
            {
                NpsSerialNo = p.NpsSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, NpsRegistrationRepository.ProcedureName)
            };
        }
    }
}
