using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.UccDetails;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/ucc")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class UccDetailsController : AppControllerBase
    {
        private readonly IUccDetailsService _service;
        public UccDetailsController(IUccDetailsService service) => _service = service;

        /// <summary>Calls SP_IUD_INFO_UCC_DTLS. Returns { iudSerialNo, iudUccCd, success, successFlag, errorMessage }.</summary>
        [HttpPost("details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(UccDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UccDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessUccDetails(
            [FromBody] Features.UccDetails.UccDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IudSerialNo", r.IudSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new UccDetailsParams
            {
                IudSerialNo = r.IudSerialNo,
                IudUccCd = r.IudUccCd.Trim(),
                IudMatchAccnt = Normalize(r.IudMatchAccnt),
                IudModifiedBy = client,
                IudModifyDt = r.IudModifyDt ?? DateTime.UtcNow,
                Caller = r.Caller.Trim()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
