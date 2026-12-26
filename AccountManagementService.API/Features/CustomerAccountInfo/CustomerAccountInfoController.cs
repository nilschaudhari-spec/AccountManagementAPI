using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.CustomerAccountInfo;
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
    public sealed class CustomerAccountInfoController : AppControllerBase
    {
        private readonly ICustomerAccountInfoService _service;
        public CustomerAccountInfoController(ICustomerAccountInfoService service) => _service = service;

        /// <summary>Calls SP_IAI_INFO_ACCOUNT_INFO. Bank account, customer ID, and match account numbers are redacted from logs.</summary>
        [HttpPost("customer-info")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(CustomerAccountInfoResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomerAccountInfoResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessCustomerAccountInfo(
            [FromBody] Features.CustomerAccountInfo.CustomerAccountInfoRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IaiSerialNo", r.IaiSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new CustomerAccountInfoParams
            {
                IaiSerialNo = r.IaiSerialNo,
                IaiType = Normalize(r.IaiType),
                IaiBnkAccountNo = Normalize(r.IaiBnkAccountNo),
                IaiBnkCustomerId = Normalize(r.IaiBnkCustomerId),
                IaiBnkBranchCd = Normalize(r.IaiBnkBranchCd),
                IaiBnkAccountType = Normalize(r.IaiBnkAccountType),
                IaiBnkAccountExNewFlg = Normalize(r.IaiBnkAccountExNewFlg)?.ToUpperInvariant(),
                IaiBnkAccountOpenDt = r.IaiBnkAccountOpenDt,
                IaiIkitFlg = Normalize(r.IaiIkitFlg)?.ToUpperInvariant(),
                IaiBnkAccountStatus = r.IaiBnkAccountStatus,
                IaiMatchAccountNo = Normalize(r.IaiMatchAccountNo),
                IaiMatchAccountOpenDt = r.IaiMatchAccountOpenDt,
                IaiMatchAccountStatus = r.IaiMatchAccountStatus,
                IaiEnteredBy = client,
                IaiModifiedBy = client,
                DelFlag = Normalize(r.DelFlag)?.ToUpperInvariant(),
                Caller = r.Caller.Trim(),
                MckrFlag = Normalize(r.MckrFlag)?.ToUpperInvariant(),
                IaimRemark = Normalize(r.IaimRemark),
                IcadUpgrdSerialNo = Normalize(r.IcadUpgrdSerialNo),
                IaiCpCode = Normalize(r.IaiCpCode),
                IaiClassDownloadRunNo = r.IaiClassDownloadRunNo,
                IaiBnkAccountFlag = Normalize(r.IaiBnkAccountFlag)?.ToUpperInvariant(),
                IaiBankType = Normalize(r.IaiBankType)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
