using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.NpsRegistration;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/nps")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class NpsRegistrationController : AppControllerBase
    {
        private readonly INpsRegistrationService _service;
        public NpsRegistrationController(INpsRegistrationService service) => _service = service;

        /// <summary>Calls SP_NPS_REG_UPD_DTLS_EBA. Nominee/family names, DOBs, addresses, PINs, IP, and mobile are redacted from logs.</summary>
        [HttpPost("registration")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(NpsRegistrationResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NpsRegistrationResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessRegistration(
            [FromBody] Features.NpsRegistration.NpsRegistrationRequest r,
            CancellationToken ct)
        {
            SetRecordLog("NpsSerialNo", r.NpsSerialNo);

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.ProcessAsync(new NpsRegistrationParams
            {
                NpsSerialNo = r.NpsSerialNo,
                NpsFirstNameFn = Normalize(r.NpsFirstNameFn),
                NpsMiddleNameFn = Normalize(r.NpsMiddleNameFn),
                NpsLastNameFn = Normalize(r.NpsLastNameFn),
                NpsDobFn = r.NpsDobFn,
                NpsPercentageFn = r.NpsPercentageFn,
                NpsMinorFlagFn = Normalize(r.NpsMinorFlagFn)?.ToUpperInvariant(),
                NpsNomRelationshipFn = Normalize(r.NpsNomRelationshipFn),
                NpsGuardianFirstNameFn = Normalize(r.NpsGuardianFirstNameFn),
                NpsGuardianMiddleNameFn = Normalize(r.NpsGuardianMiddleNameFn),
                NpsGuardianLastNameFn = Normalize(r.NpsGuardianLastNameFn),
                NpsFirstNameSn = Normalize(r.NpsFirstNameSn),
                NpsMiddleNameSn = Normalize(r.NpsMiddleNameSn),
                NpsLastNameSn = Normalize(r.NpsLastNameSn),
                NpsDobSn = r.NpsDobSn,
                NpsPercentageSn = r.NpsPercentageSn,
                NpsMinorFlagSn = Normalize(r.NpsMinorFlagSn)?.ToUpperInvariant(),
                NpsNomRelationshipSn = Normalize(r.NpsNomRelationshipSn),
                NpsGuardianFirstNameSn = Normalize(r.NpsGuardianFirstNameSn),
                NpsGuardianMiddleNameSn = Normalize(r.NpsGuardianMiddleNameSn),
                NpsGuardianLastNameSn = Normalize(r.NpsGuardianLastNameSn),
                NpsFirstNameTn = Normalize(r.NpsFirstNameTn),
                NpsMiddleNameTn = Normalize(r.NpsMiddleNameTn),
                NpsLastNameTn = Normalize(r.NpsLastNameTn),
                NpsDobTn = r.NpsDobTn,
                NpsPercentageTn = r.NpsPercentageTn,
                NpsMinorFlagTn = Normalize(r.NpsMinorFlagTn)?.ToUpperInvariant(),
                NpsNomRelationshipTn = Normalize(r.NpsNomRelationshipTn),
                NpsGuardianFirstNameTn = Normalize(r.NpsGuardianFirstNameTn),
                NpsGuardianMiddleNameTn = Normalize(r.NpsGuardianMiddleNameTn),
                NpsGuardianLastNameTn = Normalize(r.NpsGuardianLastNameTn),
                NpsStdCode = Normalize(r.NpsStdCode),
                NpsIfscCode = Normalize(r.NpsIfscCode)?.ToUpperInvariant(),
                NpsSmsAlert = Normalize(r.NpsSmsAlert)?.ToUpperInvariant(),
                NpsClientCategory = r.NpsClientCategory,
                NpsAppFatherFirstName = Normalize(r.NpsAppFatherFirstName),
                NpsAppFatherMidName = Normalize(r.NpsAppFatherMidName),
                NpsAppFatherLastName = Normalize(r.NpsAppFatherLastName),
                NpsPageCalling = r.NpsPageCalling.Trim(),
                NpsTierType = Normalize(r.NpsTierType),
                NpsNomi1Addr1 = Normalize(r.NpsNomi1Addr1),
                NpsNomi1Addr2 = Normalize(r.NpsNomi1Addr2),
                NpsNomi1Addr3 = Normalize(r.NpsNomi1Addr3),
                NpsNomi1CityCd = Normalize(r.NpsNomi1CityCd),
                NpsNomi1StateCd = Normalize(r.NpsNomi1StateCd),
                NpsNomi1CountryCd = Normalize(r.NpsNomi1CountryCd),
                NpsNomi1Pin = Normalize(r.NpsNomi1Pin),
                NpsNomi2Addr1 = Normalize(r.NpsNomi2Addr1),
                NpsNomi2Addr2 = Normalize(r.NpsNomi2Addr2),
                NpsNomi2Addr3 = Normalize(r.NpsNomi2Addr3),
                NpsNomi2CityCd = Normalize(r.NpsNomi2CityCd),
                NpsNomi2StateCd = Normalize(r.NpsNomi2StateCd),
                NpsNomi2CountryCd = Normalize(r.NpsNomi2CountryCd),
                NpsNomi2Pin = Normalize(r.NpsNomi2Pin),
                NpsNomi3Addr1 = Normalize(r.NpsNomi3Addr1),
                NpsNomi3Addr2 = Normalize(r.NpsNomi3Addr2),
                NpsNomi3Addr3 = Normalize(r.NpsNomi3Addr3),
                NpsNomi3CityCd = Normalize(r.NpsNomi3CityCd),
                NpsNomi3StateCd = Normalize(r.NpsNomi3StateCd),
                NpsNomi3CountryCd = Normalize(r.NpsNomi3CountryCd),
                NpsNomi3Pin = Normalize(r.NpsNomi3Pin),
                NpsCustomerQualifcation = Normalize(r.NpsCustomerQualifcation),
                NpsUpdateIp = Normalize(r.NpsUpdateIp) ?? remoteIp,
                NpsAppMotherFirstName = Normalize(r.NpsAppMotherFirstName),
                NpsAppMotherMiddleName = Normalize(r.NpsAppMotherMiddleName),
                NpsAppMotherLastName = Normalize(r.NpsAppMotherLastName),
                NpsAppMaidenFirstName = Normalize(r.NpsAppMaidenFirstName),
                NpsAppMaidenMiddleName = Normalize(r.NpsAppMaidenMiddleName),
                NpsAppMaidenLastName = Normalize(r.NpsAppMaidenLastName),
                NpsAppSpouseFirstName = Normalize(r.NpsAppSpouseFirstName),
                NpsAppSpouseMiddleName = Normalize(r.NpsAppSpouseMiddleName),
                NpsAppSpouseLastName = Normalize(r.NpsAppSpouseLastName),
                NpsAppMaritalStatus = Normalize(r.NpsAppMaritalStatus),
                NpsAppAddressSubTypePmt = Normalize(r.NpsAppAddressSubTypePmt),
                NpsAppAddressSubTypeCor = Normalize(r.NpsAppAddressSubTypeCor),
                NpsMobile = Normalize(r.NpsMobile)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
