using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.NriMatchScheme
{
    /// <summary>API response for SP_ICD_UPDATE_NRIMATCHSCHEME.</summary>
    public sealed class NriMatchSchemeResult
    {
        public long IcdSerialNo { get; init; }
        public long IcdNriCurrentScheme { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface INriMatchSchemeService
    {
        Task<NriMatchSchemeResult> UpdateAsync(NriMatchSchemeParams p, CancellationToken ct = default);
    }

    public sealed class NriMatchSchemeService : INriMatchSchemeService
    {
        private readonly INriMatchSchemeRepository _repository;
        private readonly IAppLogger<NriMatchSchemeService> _logger;

        public NriMatchSchemeService(INriMatchSchemeRepository repository, IAppLogger<NriMatchSchemeService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<NriMatchSchemeResult> UpdateAsync(NriMatchSchemeParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new NriMatchSchemeResult
            {
                IcdSerialNo = p.IcdSerialNo,
                IcdNriCurrentScheme = p.IcdNriCurrentScheme,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, NriMatchSchemeRepository.ProcedureName)
            };
        }
    }
}
