using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.SelfHelpRekyc;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/rekyc")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class SelfHelpRekycController : AppControllerBase
    {
        private readonly ISelfHelpRekycService _service;
        public SelfHelpRekycController(ISelfHelpRekycService service) => _service = service;

        /// <summary>Calls SP_SELFHELP_REKYC_EBA. Returns { serialNo, success, successFlag, verifiedFlag, errorMessage }.</summary>
        [HttpPost("self-help")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(SelfHelpRekycResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(SelfHelpRekycResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessSelfHelpRekyc(
            [FromBody] Features.SelfHelpRekyc.SelfHelpRekycRequest r,
            CancellationToken ct)
        {
            SetRecordLog("SerialNo", r.SerialNo);

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.ProcessAsync(new SelfHelpRekycParams
            {
                SerialNo = r.SerialNo,
                PanNo = r.PanNo.Trim().ToUpperInvariant(),
                Caller = r.Caller.Trim(),
                UidaiAddress = Normalize(r.UidaiAddress),
                City = Normalize(r.City),
                State = Normalize(r.State),
                Country = Normalize(r.Country),
                Pincode = Normalize(r.Pincode),
                Email = Normalize(r.Email),
                EmailRelation = Normalize(r.EmailRelation),
                Mobile = Normalize(r.Mobile),
                MobileRelation = Normalize(r.MobileRelation),
                UpdateIp = Normalize(r.UpdateIp) ?? remoteIp,
                EmModEsignedFor = Normalize(r.EmModEsignedFor)?.ToUpperInvariant(),
                EmModEsignedDt = r.EmModEsignedDt,
                MaritialStatus = Normalize(r.MaritialStatus),
                AadharLast4Dgt = Normalize(r.AadharLast4Dgt)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
