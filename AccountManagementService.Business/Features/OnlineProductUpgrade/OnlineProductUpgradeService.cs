using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.OnlineProductUpgrade
{
    /// <summary>API response for SP_ONLINE_PRODUCT_UPGRADE.</summary>
    public sealed class OnlineProductUpgradeResult
    {
        public long UsrCategory { get; init; }
        public long? NewUsrCategory { get; init; }
        public bool Success { get; init; }
        public string? StatusFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IOnlineProductUpgradeService
    {
        Task<OnlineProductUpgradeResult> UpgradeAsync(OnlineProductUpgradeParams p, CancellationToken ct = default);
    }

    public sealed class OnlineProductUpgradeService : IOnlineProductUpgradeService
    {
        private readonly IOnlineProductUpgradeRepository _repository;
        private readonly IAppLogger<OnlineProductUpgradeService> _logger;

        public OnlineProductUpgradeService(IOnlineProductUpgradeRepository repository, IAppLogger<OnlineProductUpgradeService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<OnlineProductUpgradeResult> UpgradeAsync(OnlineProductUpgradeParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.StatusFlag);

            return new OnlineProductUpgradeResult
            {
                UsrCategory = p.UsrCategory,
                NewUsrCategory = o.NewUsrCategory,
                Success = ok,
                StatusFlag = o.StatusFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMessage, _logger, OnlineProductUpgradeRepository.ProcedureName)
            };
        }
    }
}
