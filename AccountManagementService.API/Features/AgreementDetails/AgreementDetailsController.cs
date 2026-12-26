using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.AgreementDetails;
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
    public sealed class AgreementDetailsController : AppControllerBase
    {
        private readonly IAgreementDetailsService _service;
        public AgreementDetailsController(IAgreementDetailsService service) => _service = service;

        /// <summary>Calls SP_IEAD_EBA. Returns { ieadSerialNo, ieadAgreementCd, success, successFlag, errorMessage }.</summary>
        [HttpPost("agreement-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(AgreementDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgreementDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessAgreementDetails(
            [FromBody] Features.AgreementDetails.AgreementDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IeadSerialNo", r.IeadSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new AgreementDetailsParams
            {
                IeadSerialNo = r.IeadSerialNo,
                IeadAgreementCd = r.IeadAgreementCd.Trim(),
                IeadAgreementDt = r.IeadAgreementDt,
                IeadRemarks = Normalize(r.IeadRemarks),
                IeadEnteredBy = client,
                IeadModifiedBy = client,
                IeadActiveFlag = Normalize(r.IeadActiveFlag)?.ToUpperInvariant(),
                Caller = r.Caller.Trim()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
