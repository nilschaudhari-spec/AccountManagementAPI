using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.IdentificationDetails
{
    /// <summary>API response for SP_IID_INFO_IDEN_DTLS_EBA.</summary>
    public sealed class IdentificationDetailsResult
    {
        public long IidSerialNo { get; init; }
        public string IidType { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IIdentificationDetailsService
    {
        Task<IdentificationDetailsResult> ProcessAsync(IdentificationDetailsParams p, CancellationToken ct = default);
    }

    public sealed class IdentificationDetailsService : IIdentificationDetailsService
    {
        private readonly IIdentificationDetailsRepository _repository;
        private readonly IAppLogger<IdentificationDetailsService> _logger;

        public IdentificationDetailsService(IIdentificationDetailsRepository repository, IAppLogger<IdentificationDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IdentificationDetailsResult> ProcessAsync(IdentificationDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new IdentificationDetailsResult
            {
                IidSerialNo = p.IidSerialNo,
                IidType = p.IidType,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, IdentificationDetailsRepository.ProcedureName)
            };
        }
    }
}
