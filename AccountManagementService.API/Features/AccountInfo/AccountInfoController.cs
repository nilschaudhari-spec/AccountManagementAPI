using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.AccountInfo;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class AccountInfoController : AppControllerBase
    {
        private readonly IAccountInfoService _service;
        public AccountInfoController(IAccountInfoService service) => _service = service;

        /// <summary>Calls SP_IAI_INFO_ACCOUNT_INFO_EBA. Bank account and match account numbers are redacted from logs.</summary>
        [HttpPost("info")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(AccountInfoResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AccountInfoResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessAccountInfo(
            [FromBody] Features.AccountInfo.AccountInfoRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IaiSerialNo", r.IaiSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new AccountInfoParams
            {
                IaiSerialNo = r.IaiSerialNo,
                IaiType = Normalize(r.IaiType),
                IaiBnkAccountNo = Normalize(r.IaiBnkAccountNo),
                IaiMatchAccountNo = Normalize(r.IaiMatchAccountNo),
                IaiMatchAccountOpenDt = r.IaiMatchAccountOpenDt,
                IaiMatchAccountStatus = r.IaiMatchAccountStatus,
                IaiEnteredBy = client,
                Caller = r.Caller.Trim(),
                IaiBnkBranchCd = Normalize(r.IaiBnkBranchCd),
                IaiBnkAccountType = Normalize(r.IaiBnkAccountType),
                IaiBnkAccountOpenDt = r.IaiBnkAccountOpenDt,
                IaiBnkAccountFlag = Normalize(r.IaiBnkAccountFlag)?.ToUpperInvariant()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
