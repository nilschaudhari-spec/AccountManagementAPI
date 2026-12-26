using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.NriMatchScheme;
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
    public sealed class NriMatchSchemeController : AppControllerBase
    {
        private readonly INriMatchSchemeService _service;
        public NriMatchSchemeController(INriMatchSchemeService service) => _service = service;

        /// <summary>Calls SP_ICD_UPDATE_NRIMATCHSCHEME. Returns { icdSerialNo, icdNriCurrentScheme, success, successFlag, errorMessage }.</summary>
        [HttpPost("nri-match-scheme")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(NriMatchSchemeResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NriMatchSchemeResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> UpdateNriMatchScheme(
            [FromBody] Features.NriMatchScheme.NriMatchSchemeRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IcdSerialNo", r.IcdSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.UpdateAsync(new NriMatchSchemeParams
            {
                IcdSerialNo = r.IcdSerialNo,
                IcdNriCategoryType = r.IcdNriCategoryType.Trim(),
                IcdNriBaseScheme = r.IcdNriBaseScheme,
                IcdNriCurrentScheme = r.IcdNriCurrentScheme,
                IcdEnteredBy = client,
                IcdModifiedBy = client,
                DelFlag = Normalize(r.DelFlag)?.ToUpperInvariant()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
