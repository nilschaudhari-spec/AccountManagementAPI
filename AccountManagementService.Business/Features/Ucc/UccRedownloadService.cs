using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.Ucc
{
    public sealed record UccRedownloadResult(
        long SerialNumber,
        bool Success,
        string? Message,
        IReadOnlyDictionary<string, object?> OutputParameters);

    public interface IUccRedownloadService
    {
        Task<UccRedownloadResult> ProcessAsync(UccRedownloadParams p, CancellationToken ct = default);
    }

    public sealed class UccRedownloadService : IUccRedownloadService
    {
        private readonly IUccRedownloadRepository _repository;
        private readonly IAppLogger<UccRedownloadService> _logger;

        public UccRedownloadService(IUccRedownloadRepository repository, IAppLogger<UccRedownloadService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<UccRedownloadResult> ProcessAsync(UccRedownloadParams p, CancellationToken ct = default)
        {
            var raw = await _repository.ExecuteAsync(p, ct);
            var msg = OracleErrorMessageSanitizer.Sanitize(raw, _logger, UccRedownloadRepository.ProcedureName);

            // Convention assumed: empty/NULL or "SUCCESS" in v_error_msg = OK; anything else = failure text.
            var ok = string.IsNullOrEmpty(msg) || msg.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase);
            return new UccRedownloadResult(p.SerialNumber, ok, msg,
                new Dictionary<string, object?> { ["v_error_msg"] = msg });
        }
    }
}
