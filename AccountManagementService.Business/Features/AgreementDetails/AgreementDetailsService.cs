using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.AgreementDetails
{
    /// <summary>API response for SP_IEAD_EBA.</summary>
    public sealed class AgreementDetailsResult
    {
        public long IeadSerialNo { get; init; }
        public string IeadAgreementCd { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IAgreementDetailsService
    {
        Task<AgreementDetailsResult> ProcessAsync(AgreementDetailsParams p, CancellationToken ct = default);
    }

    public sealed class AgreementDetailsService : IAgreementDetailsService
    {
        private readonly IAgreementDetailsRepository _repository;
        private readonly IAppLogger<AgreementDetailsService> _logger;

        public AgreementDetailsService(IAgreementDetailsRepository repository, IAppLogger<AgreementDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<AgreementDetailsResult> ProcessAsync(AgreementDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new AgreementDetailsResult
            {
                IeadSerialNo = p.IeadSerialNo,
                IeadAgreementCd = p.IeadAgreementCd,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, AgreementDetailsRepository.ProcedureName)
            };
        }
    }
}
