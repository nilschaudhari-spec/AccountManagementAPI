using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.DpDataPush;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/dp")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class DpDataPushController : AppControllerBase
    {
        private readonly IDpDataPushService _service;
        public DpDataPushController(IDpDataPushService service) => _service = service;

        /// <summary>Calls SP_IDDP_INFO_DP_DATA_PUSH_EBA. DP client ID, mobile, and email are redacted from logs.</summary>
        [HttpPost("data-push")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(DpDataPushResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(DpDataPushResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> PushData(
            [FromBody] Features.DpDataPush.DpDataPushRequest r,
            CancellationToken ct)
        {
            var serialNo = r.SerialNo.Trim();
            SetRecordLog("SerialNo", serialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.PushAsync(new DpDataPushParams
            {
                AppCaller = r.AppCaller.Trim(),
                DpClientId = r.DpClientId.Trim(),
                SerialNo = serialNo,
                Mobile = Normalize(r.Mobile),
                Email = Normalize(r.Email),
                Type = Normalize(r.Type),
                UpdateFlag = Normalize(r.UpdateFlag)?.ToUpperInvariant(),
                EnteredBy = client,
                RecordType = Normalize(r.RecordType)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
