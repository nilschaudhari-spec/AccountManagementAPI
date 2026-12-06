using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.EclsReenable;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/ecls")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class EclsReenableController : AppControllerBase
    {
        private readonly IEclsReenableService _service;
        public EclsReenableController(IEclsReenableService service) => _service = service;

        /// <summary>Calls SP_REENABLE_FOR_ECLS_INCRMNTL. Returns { serialNo, success, successFlag, errorMessage }.</summary>
        [HttpPost("reenable")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(EclsReenableResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EclsReenableResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Reenable(
            [FromBody] Features.EclsReenable.EclsReenableRequest r,
            CancellationToken ct)
        {
            SetRecordLog("SerialNo", r.SerialNo);

            var result = await _service.ReenableAsync(new EclsReenableParams(
                r.Caller.Trim(),
                r.SerialNo.Trim(),
                r.Flag.Trim()), ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
