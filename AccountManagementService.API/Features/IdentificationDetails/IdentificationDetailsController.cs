using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.IdentificationDetails;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class IdentificationDetailsController : AppControllerBase
    {
        private readonly IIdentificationDetailsService _service;
        public IdentificationDetailsController(IIdentificationDetailsService service) => _service = service;

        /// <summary>Calls SP_IID_INFO_IDEN_DTLS_EBA. Identity document numbers and details are redacted from logs.</summary>
        [HttpPost("identification-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(IdentificationDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(IdentificationDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessIdentificationDetails(
            [FromBody] Features.IdentificationDetails.IdentificationDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IidSerialNo", r.IidSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new IdentificationDetailsParams
            {
                IidSerialNo = r.IidSerialNo,
                IidType = r.IidType.Trim(),
                IidNo = r.IidNo.Trim(),
                IidIssueDt = r.IidIssueDt,
                IidExpiryDt = r.IidExpiryDt,
                IidIssuePlace = Normalize(r.IidIssuePlace),
                IidDet = Normalize(r.IidDet),
                IidVerifyFlg = Normalize(r.IidVerifyFlg)?.ToUpperInvariant(),
                IidBranchCode = Normalize(r.IidBranchCode),
                IidEnteredBy = client,
                IidModifiedBy = client,
                DelFlag = Normalize(r.DelFlag)?.ToUpperInvariant(),
                IidJhAlias = r.IidJhAlias,
                IidBankType = Normalize(r.IidBankType),
                AppCaller = r.AppCaller.Trim()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
