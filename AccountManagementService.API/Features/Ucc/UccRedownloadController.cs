using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.Business.Features.Ucc;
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
    public sealed class UccRedownloadController : AppControllerBase
    {
        private readonly IUccRedownloadService _service;
        public UccRedownloadController(IUccRedownloadService service) => _service = service;

        /// <summary>Runs SP_UCC_REDOWNLOAD_PROCESS. Returns { serialNumber, success, message }.</summary>
        [HttpPost("redownload")]
        [EnableRateLimiting("strict")]
        [ProducesResponseType(typeof(UccRedownloadResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UccRedownloadResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Redownload([FromBody] Features.Ucc.UccRedownloadRequest r, CancellationToken ct)
        {
            SetRecordLog("SerialNumber", r.SerialNumber);

            // Audit identity comes strictly from the authenticated API client, never from the request body.
            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");
            var u = (string? s) => (s ?? "N").ToUpperInvariant();

            var result = await _service.ProcessAsync(new UccRedownloadParams(
                r.SerialNumber,
                u(r.Bse), u(r.Nse), u(r.Fno), u(r.Cdx),
                u(r.AtsBse), u(r.AtsFno), u(r.AtsNse),
                u(r.All), u(r.Mcx),
                client, client,
                u(r.EmailMobileChange)), ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
