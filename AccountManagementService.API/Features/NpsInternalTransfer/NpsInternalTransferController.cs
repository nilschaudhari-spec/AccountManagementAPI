using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.NpsInternalTransfer;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/nps")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class NpsInternalTransferController : AppControllerBase
    {
        private readonly INpsInternalTransferService _service;
        public NpsInternalTransferController(INpsInternalTransferService service) => _service = service;

        /// <summary>Calls SP_NPS_INT_TRN_EBA. Source PAN travels in the body only and is redacted from logs.</summary>
        [HttpPost("internal-transfer")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(NpsInternalTransferResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NpsInternalTransferResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Transfer(
            [FromBody] Features.NpsInternalTransfer.NpsInternalTransferRequest r,
            CancellationToken ct)
        {
            SetRecordLog("NpsSourceSerialNo", r.NpsSourceSerialNo);

            var result = await _service.TransferAsync(new NpsInternalTransferParams
            {
                NpsSourceSerialNo = r.NpsSourceSerialNo,
                NpsDestSerialNo = r.NpsDestSerialNo,
                NpsSourcePan = r.NpsSourcePan.Trim().ToUpperInvariant(),
                NpsPageCalling = r.NpsPageCalling.Trim()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
