using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.GenerateOio;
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
    public sealed class GenerateOioController : AppControllerBase
    {
        private readonly IGenerateOioService _service;
        public GenerateOioController(IGenerateOioService service) => _service = service;

        /// <summary>Calls SP_GENERATE_OIO_FOR_SITE_EBA. Credentials and PII are redacted from logs.</summary>
        [HttpPost("generate-oio")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(GenerateOioResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GenerateOioResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GenerateOio(
            [FromBody] Features.GenerateOio.GenerateOioRequest r,
            CancellationToken ct)
        {
            var callerPage = r.CallerPage.Trim();
            SetRecordLog("CallerPage", callerPage);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.GenerateAsync(new GenerateOioParams
            {
                IfaCode = Normalize(r.IfaCode),
                IcdCustType = Normalize(r.IcdCustType),
                IcdPanNo = r.IcdPanNo.Trim().ToUpperInvariant(),
                IpdSex = Normalize(r.IpdSex)?.ToUpperInvariant(),
                IpdDob = r.IpdDob,
                IpdTitle = Normalize(r.IpdTitle),
                IpdFirstName = Normalize(r.IpdFirstName),
                IpdMiddleName = Normalize(r.IpdMiddleName),
                IpdLastName = Normalize(r.IpdLastName),
                IadCorAddress1 = Normalize(r.IadCorAddress1),
                IadCorAddress2 = Normalize(r.IadCorAddress2),
                IadCorAddress3 = Normalize(r.IadCorAddress3),
                IadPemtAddress1 = Normalize(r.IadPemtAddress1),
                IadPemtAddress2 = Normalize(r.IadPemtAddress2),
                IadPemtAddress3 = Normalize(r.IadPemtAddress3),
                IadCityCd = Normalize(r.IadCityCd),
                IadStateCd = Normalize(r.IadStateCd),
                IadCountryCd = Normalize(r.IadCountryCd),
                IadPin = Normalize(r.IadPin),
                IadUpdateIp = Normalize(r.IadUpdateIp) ?? remoteIp,
                IpdEmail = Normalize(r.IpdEmail),
                IadMobile = Normalize(r.IadMobile),
                IcdOccCd = Normalize(r.IcdOccCd),
                IcdIncomeCatCd = Normalize(r.IcdIncomeCatCd),
                CallerId = Normalize(r.CallerId) ?? client,
                CallerPage = callerPage,
                UserId = Normalize(r.UserId),
                Password = string.IsNullOrEmpty(r.Password) ? null : r.Password,
                ExistingCust = Normalize(r.ExistingCust)?.ToUpperInvariant(),
                IadMobileRelation = Normalize(r.IadMobileRelation),
                IpdEmailRelation = Normalize(r.IpdEmailRelation),
                MrfTaxStatus = Normalize(r.MrfTaxStatus)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
