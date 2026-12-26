using AccountManagementService.Business.Shared;
using AccountManagementService.CrossCutting.Logging;
using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;

namespace AccountManagementService.Business.Features.PersonalDetails
{
    /// <summary>API response for SP_IPD_INFO_PERSONAL_DTLS_EBA.</summary>
    public sealed class PersonalDetailsResult
    {
        public long IpdSerialNo { get; init; }
        public bool Success { get; init; }
        public string? SuccessFlag { get; init; }
        public string? ErrorMessage { get; init; }
    }

    public interface IPersonalDetailsService
    {
        Task<PersonalDetailsResult> ProcessAsync(PersonalDetailsParams p, CancellationToken ct = default);
    }

    public sealed class PersonalDetailsService : IPersonalDetailsService
    {
        private readonly IPersonalDetailsRepository _repository;
        private readonly IAppLogger<PersonalDetailsService> _logger;

        public PersonalDetailsService(IPersonalDetailsRepository repository, IAppLogger<PersonalDetailsService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<PersonalDetailsResult> ProcessAsync(PersonalDetailsParams p, CancellationToken ct = default)
        {
            var o = await _repository.ExecuteAsync(p, ct);
            var ok = OracleFlagParser.IsSuccess(o.SuccessFlag);

            return new PersonalDetailsResult
            {
                IpdSerialNo = p.IpdSerialNo,
                Success = ok,
                SuccessFlag = o.SuccessFlag,
                ErrorMessage = OracleErrorMessageSanitizer.Sanitize(o.ErrorMsg, _logger, PersonalDetailsRepository.ProcedureName)
            };
        }
    }
}
