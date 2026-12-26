using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.UccDetails
{
    /// <summary>API response for SP_IUD_INFO_UCC_DTLS.</summary>
    public sealed class UccDetailsResult
    {
        public long IudSerialNo { get; init; }
        public string IudUccCd { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IUccDetailsService
    {
        Task<UccDetailsResult> ProcessAsync(UccDetailsParams p, CancellationToken ct = default);
    }

    public sealed class UccDetailsService : IUccDetailsService
    {
        private readonly IUccDetailsRepository _repository;
        private readonly IAppLogger<UccDetailsService> _logger;

        public UccDetailsService(IUccDetailsRepository repository, IAppLogger<UccDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<UccDetailsResult> ProcessAsync(UccDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new UccDetailsResult
            {
                IudSerialNo = p.IudSerialNo,
                IudUccCd = p.IudUccCd,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, UccDetailsRepository.ProcedureName)
            };
        }
    }
}
