using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.Cersai;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/cersai")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class CersaiReqDtlsController : AppControllerBase
    {
        private readonly ICersaiReqDtlsService _service;
        public CersaiReqDtlsController(ICersaiReqDtlsService service) => _service = service;

        /// <summary>Calls SP_ICRD_INFO_CERSAI_REQ_DTLS_EBA. PAN travels in the body only.</summary>
        [HttpPost("request-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(CersaiReqDtlsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CersaiReqDtlsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessRequestDetails(
            [FromBody] Features.Cersai.CersaiReqDtlsRequest r,
            CancellationToken ct)
        {
            var caller = r.Caller.Trim();
            SetRecordLog("Caller", caller);

            var result = await _service.ProcessAsync(new CersaiReqDtlsParams
            {
                PanNo = r.PanNo.Trim().ToUpperInvariant(),
                Caller = caller
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
