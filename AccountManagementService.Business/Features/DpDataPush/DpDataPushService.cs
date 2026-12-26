using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.DpDataPush
{
    /// <summary>API response for SP_IDDP_INFO_DP_DATA_PUSH_EBA.</summary>
    public sealed class DpDataPushResult
    {
        public string SerialNo { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IDpDataPushService
    {
        Task<DpDataPushResult> PushAsync(DpDataPushParams p, CancellationToken ct = default);
    }

    public sealed class DpDataPushService : IDpDataPushService
    {
        private readonly IDpDataPushRepository _repository;
        private readonly IAppLogger<DpDataPushService> _logger;

        public DpDataPushService(IDpDataPushRepository repository, IAppLogger<DpDataPushService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<DpDataPushResult> PushAsync(DpDataPushParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new DpDataPushResult
            {
                SerialNo = p.SerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, DpDataPushRepository.ProcedureName)
            };
        }
    }
}
