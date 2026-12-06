using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.EclsReenable
{
    /// <summary>API response for SP_REENABLE_FOR_ECLS_INCRMNTL.</summary>
    public sealed class EclsReenableResult
    {
        public string SerialNo { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IEclsReenableService
    {
        Task<EclsReenableResult> ReenableAsync(EclsReenableParams p, CancellationToken ct = default);
    }

    public sealed class EclsReenableService : IEclsReenableService
    {
        private readonly IEclsReenableRepository _repository;
        private readonly IAppLogger<EclsReenableService> _logger;

        public EclsReenableService(IEclsReenableRepository repository, IAppLogger<EclsReenableService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<EclsReenableResult> ReenableAsync(EclsReenableParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new EclsReenableResult
            {
                SerialNo = p.SerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, EclsReenableRepository.ProcedureName)
            };
        }
    }
}
