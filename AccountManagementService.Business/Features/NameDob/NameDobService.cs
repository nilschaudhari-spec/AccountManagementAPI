using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.NameDob
{
    /// <summary>API response for SP_GET_NAME_DOB.</summary>
    public sealed class NameDobResult
    {
        public long SerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        [Sensitive] public string? Name { get; init; }
        [Sensitive] public string? Dob { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface INameDobService
    {
        Task<NameDobResult> GetAsync(NameDobParams p, CancellationToken ct = default);
    }

    public sealed class NameDobService : INameDobService
    {
        private readonly INameDobRepository _repository;
        private readonly IAppLogger<NameDobService> _logger;

        public NameDobService(INameDobRepository repository, IAppLogger<NameDobService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<NameDobResult> GetAsync(NameDobParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new NameDobResult
            {
                SerialNo = p.SerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                Name = o.Name,
                Dob = o.Dob,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, NameDobRepository.ProcedureName)
            };
        }
    }
}
