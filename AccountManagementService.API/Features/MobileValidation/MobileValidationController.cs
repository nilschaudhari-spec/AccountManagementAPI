using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.MobileValidation;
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
    public sealed class MobileValidationController : AppControllerBase
    {
        private readonly IMobileValidationService _service;
        public MobileValidationController(IMobileValidationService service) => _service = service;

        /// <summary>Calls SP_IAD_MOBILE_VALIDATION. Mobile and DOB travel in the body only.</summary>
        [HttpPost("mobile-validation")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(MobileValidationResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MobileValidationResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ValidateMobile(
            [FromBody] Features.MobileValidation.MobileValidationRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IadSerialNo", r.IadSerialNo);

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ValidateAsync(new MobileValidationParams
            {
                IadSerialNo = r.IadSerialNo,
                IadAddressType = r.IadAddressType.Trim(),
                IadMobile = Normalize(r.IadMobile),
                IadMobileRelation = Normalize(r.IadMobileRelation),
                Caller = r.Caller.Trim(),
                IpdDob = r.IpdDob,
                IpdSex = Normalize(r.IpdSex),
                MaritalStatusSpouse = Normalize(r.MaritalStatusSpouse)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
