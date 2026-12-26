using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.SelfHelpRekyc
{
    /// <summary>API response for SP_SELFHELP_REKYC_EBA.</summary>
    public sealed class SelfHelpRekycResult
    {
        public long SerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? VerifiedFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface ISelfHelpRekycService
    {
        Task<SelfHelpRekycResult> ProcessAsync(SelfHelpRekycParams p, CancellationToken ct = default);
    }

    public sealed class SelfHelpRekycService : ISelfHelpRekycService
    {
        private readonly ISelfHelpRekycRepository _repository;
        private readonly IAppLogger<SelfHelpRekycService> _logger;

        public SelfHelpRekycService(ISelfHelpRekycRepository repository, IAppLogger<SelfHelpRekycService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<SelfHelpRekycResult> ProcessAsync(SelfHelpRekycParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new SelfHelpRekycResult
            {
                SerialNo = p.SerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                VerifiedFlag = o.VerifiedFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, SelfHelpRekycRepository.ProcedureName)
            };
        }
    }
}
