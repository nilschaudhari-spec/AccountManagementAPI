using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.KraDetails;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/kra")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class KraDetailsController : AppControllerBase
    {
        private readonly IKraDetailsService _service;
        public KraDetailsController(IKraDetailsService service) => _service = service;

        /// <summary>Calls SP_IKD_INFO_KRA_DTLS_EBA. PAN, token, email, and mobile are redacted from logs.</summary>
        [HttpPost("details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(KraDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(KraDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessKraDetails(
            [FromBody] Features.KraDetails.KraDetailsRequest r,
            CancellationToken ct)
        {
            var caller = r.AppCallerName.Trim();
            SetRecordLog("AppCallerName", caller);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new KraDetailsParams
            {
                IkdPanNo = r.IkdPanNo.Trim().ToUpperInvariant(),
                IkdStatus = Normalize(r.IkdStatus),
                IkdStatusDtInKra = r.IkdStatusDtInKra,
                IkdRejectionRemark = Normalize(r.IkdRejectionRemark),
                IkdDumpType = Normalize(r.IkdDumpType)?.ToUpperInvariant(),
                IkdDownloadDt = r.IkdDownloadDt,
                IkdInsertedBy = client,
                IkdModifyBy = client,
                IkdKraProvider = r.IkdKraProvider,
                AppCallerName = caller,
                IkdToken = Normalize(r.IkdToken),
                IkdTokenDate = r.IkdTokenDate,
                IkdWebsvcStatusCode = Normalize(r.IkdWebsvcStatusCode),
                IkdWebsvcStatusDate = r.IkdWebsvcStatusDate,
                IkdStatusUpdateBy = client,
                IkdWebsvcKraDate = r.IkdWebsvcKraDate,
                IkdKycMode = r.IkdKycMode,
                IkdIpvFlag = Normalize(r.IkdIpvFlag)?.ToUpperInvariant(),
                IkdCvlkraAppEntryDt = r.IkdCvlkraAppEntryDt,
                IkdCvlkraAppModDt = r.IkdCvlkraAppModDt,
                IkdCvlkraAppUpdtStatus = Normalize(r.IkdCvlkraAppUpdtStatus),
                IkdCvlkraAppHldDactRmk = Normalize(r.IkdCvlkraAppHldDactRmk),
                IkdCvlkraAppUpdtRmks = Normalize(r.IkdCvlkraAppUpdtRmks),
                IkdCvlkraAppStatusDelta = Normalize(r.IkdCvlkraAppStatusDelta),
                IkdCvlkraAppUboFlag = Normalize(r.IkdCvlkraAppUboFlag)?.ToUpperInvariant(),
                IkdCvlkraAppResStatus = Normalize(r.IkdCvlkraAppResStatus),
                IkdCvlkraAppEmail = Normalize(r.IkdCvlkraAppEmail),
                IkdCvlkraAppMobile = Normalize(r.IkdCvlkraAppMobile),
                IkdCvlkraAppCorrAddPrf = Normalize(r.IkdCvlkraAppCorrAddPrf),
                IkdCvlkraAppPerAddPrf = Normalize(r.IkdCvlkraAppPerAddPrf)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
