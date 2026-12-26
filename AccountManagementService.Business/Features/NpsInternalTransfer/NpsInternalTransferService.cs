using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.NpsInternalTransfer
{
    /// <summary>API response for SP_NPS_INT_TRN_EBA.</summary>
    public sealed class NpsInternalTransferResult
    {
        public long NpsSourceSerialNo { get; init; }
        public long NpsDestSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface INpsInternalTransferService
    {
        Task<NpsInternalTransferResult> TransferAsync(NpsInternalTransferParams p, CancellationToken ct = default);
    }

    public sealed class NpsInternalTransferService : INpsInternalTransferService
    {
        private readonly INpsInternalTransferRepository _repository;
        private readonly IAppLogger<NpsInternalTransferService> _logger;

        public NpsInternalTransferService(INpsInternalTransferRepository repository, IAppLogger<NpsInternalTransferService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<NpsInternalTransferResult> TransferAsync(NpsInternalTransferParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new NpsInternalTransferResult
            {
                NpsSourceSerialNo = p.NpsSourceSerialNo,
                NpsDestSerialNo = p.NpsDestSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, NpsInternalTransferRepository.ProcedureName)
            };
        }
    }
}
