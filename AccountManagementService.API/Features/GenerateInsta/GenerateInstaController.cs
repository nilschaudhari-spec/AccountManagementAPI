using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.GenerateInsta;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/onboarding")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class GenerateInstaController : AppControllerBase
    {
        private readonly IGenerateInstaService _service;
        public GenerateInstaController(IGenerateInstaService service) => _service = service;

        /// <summary>Calls SP_GENERATE_INSTA_FOR_SITE. PAN, user ID, password, IP, and mobile are redacted from logs.</summary>
        [HttpPost("generate-insta")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(GenerateInstaResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GenerateInstaResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GenerateInsta(
            [FromBody] Features.GenerateInsta.GenerateInstaRequest r,
            CancellationToken ct)
        {
            var callerPage = r.CallerPage.Trim();
            SetRecordLog("CallerPage", callerPage);

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.GenerateAsync(new GenerateInstaParams
            {
                PanNo = r.PanNo.Trim().ToUpperInvariant(),
                UserId = Normalize(r.UserId),
                Password = string.IsNullOrEmpty(r.Password) ? null : r.Password,
                ExistingCust = Normalize(r.ExistingCust)?.ToUpperInvariant(),
                UpdateIp = Normalize(r.UpdateIp) ?? remoteIp,
                CallerPage = callerPage,
                FormNo = Normalize(r.FormNo),
                IedEmployerNameOthers = Normalize(r.IedEmployerNameOthers),
                IedClientDesgOthers = Normalize(r.IedClientDesgOthers),
                IedEmployerCode = Normalize(r.IedEmployerCode),
                IedClientDesgCode = Normalize(r.IedClientDesgCode),
                IadMobile = Normalize(r.IadMobile)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
