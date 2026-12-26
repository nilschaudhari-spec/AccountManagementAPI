using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.ClientDetails;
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
    public sealed class ClientDetailsController : AppControllerBase
    {
        private readonly IClientDetailsService _service;
        public ClientDetailsController(IClientDetailsService service) => _service = service;

        /// <summary>Calls SP_ICD_INFO_CLIENT_DTLS_EBA. Returns { icdSerialNo, success, successFlag, errorMessage }.</summary>
        [HttpPost("client-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(ClientDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ClientDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessClientDetails(
            [FromBody] Features.ClientDetails.ClientDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IcdSerialNo", r.IcdSerialNo);

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new ClientDetailsParams
            {
                IcdSerialNo = r.IcdSerialNo,
                IcdRskCtgry = Normalize(r.IcdRskCtgry),
                IcdGstRegistered = Normalize(r.IcdGstRegistered)?.ToUpperInvariant(),
                IcdGstin = Normalize(r.IcdGstin)?.ToUpperInvariant(),
                IcdGstSpclExemption = Normalize(r.IcdGstSpclExemption),
                PageName = r.PageName.Trim(),
                IcdBrkgMdlFlg = Normalize(r.IcdBrkgMdlFlg)?.ToUpperInvariant()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
