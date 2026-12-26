using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.FnoCdxValidation;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/validations")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class FnoCdxValidationController : AppControllerBase
    {
        private readonly IFnoCdxValidationService _service;
        public FnoCdxValidationController(IFnoCdxValidationService service) => _service = service;

        /// <summary>Calls SP_FNO_CDX_VALIDATIONS. Returns { validationType, success, successFlag, isValidated, validationFlag, errorMessage }.</summary>
        [HttpPost("fno-cdx")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(FnoCdxValidationResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(FnoCdxValidationResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ValidateFnoCdx(
            [FromBody] Features.FnoCdxValidation.FnoCdxValidationRequest r,
            CancellationToken ct)
        {
            var caller = r.Caller.Trim();
            SetRecordLog("Caller", caller);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            var result = await _service.ValidateAsync(new FnoCdxValidationParams
            {
                MatchAccountNo = r.MatchAccountNo.Trim(),
                Caller = caller,
                TobeEnableFlg = r.TobeEnableFlg.Trim().ToUpperInvariant(),
                ValidationType = r.ValidationType.Trim().ToUpperInvariant(),
                EnteredBy = client,
                ModifiedBy = client
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
