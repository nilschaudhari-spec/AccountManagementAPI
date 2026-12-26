using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.AddressDetails;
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
    public sealed class AddressDetailsController : AppControllerBase
    {
        private readonly IAddressDetailsService _service;
        public AddressDetailsController(IAddressDetailsService service) => _service = service;

        /// <summary>Calls SP_IAD_INFO_ADDRESS_DTLS_EBA. Street addresses, phone/mobile, PIN, and IP are redacted from logs.</summary>
        [HttpPost("address-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(AddressDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AddressDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessAddressDetails(
            [FromBody] Features.AddressDetails.AddressDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IadSerialNo", r.IadSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.ProcessAsync(new AddressDetailsParams
            {
                IadSerialNo = r.IadSerialNo,
                IadAddressType = r.IadAddressType.Trim(),
                IadAddress1 = Normalize(r.IadAddress1),
                IadAddress2 = Normalize(r.IadAddress2),
                IadAddress3 = Normalize(r.IadAddress3),
                IadAddress4 = Normalize(r.IadAddress4),
                IadCityCd = Normalize(r.IadCityCd),
                IadStateCd = Normalize(r.IadStateCd),
                IadCountryCd = Normalize(r.IadCountryCd),
                IadPin = Normalize(r.IadPin),
                IadTelRes = Normalize(r.IadTelRes),
                IadTelOff = Normalize(r.IadTelOff),
                IadMobile = Normalize(r.IadMobile),
                IadMailAddressFlg = Normalize(r.IadMailAddressFlg)?.ToUpperInvariant(),
                IadEnteredBy = client,
                IadModifiedBy = client,
                DelFlag = Normalize(r.DelFlag)?.ToUpperInvariant(),
                IadJhAlias = r.IadJhAlias,
                IadPageName = r.IadPageName.Trim(),
                IadUpdateIp = Normalize(r.IadUpdateIp) ?? remoteIp,
                IadUpdateChannel = Normalize(r.IadUpdateChannel),
                IadTelOffIsd = Normalize(r.IadTelOffIsd),
                IadTelOffStd = Normalize(r.IadTelOffStd),
                IadTelResIsd = Normalize(r.IadTelResIsd),
                IadTelResStd = Normalize(r.IadTelResStd),
                IadMobileIsd = Normalize(r.IadMobileIsd),
                IadMobileRelation = Normalize(r.IadMobileRelation),
                IadRmPreferredLocPin = Normalize(r.IadRmPreferredLocPin),
                IadAddressSubType = Normalize(r.IadAddressSubType)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
