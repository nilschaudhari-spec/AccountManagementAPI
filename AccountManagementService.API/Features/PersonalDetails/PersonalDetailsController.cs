using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.PersonalDetails;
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
    public sealed class PersonalDetailsController : AppControllerBase
    {
        private readonly IPersonalDetailsService _service;
        public PersonalDetailsController(IPersonalDetailsService service) => _service = service;

        /// <summary>Calls SP_IPD_INFO_PERSONAL_DTLS_EBA. PII, TINs, and IP addresses are redacted from logs.</summary>
        [HttpPost("personal-details")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(PersonalDetailsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(PersonalDetailsResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessPersonalDetails(
            [FromBody] Features.PersonalDetails.PersonalDetailsRequest r,
            CancellationToken ct)
        {
            SetRecordLog("IpdSerialNo", r.IpdSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _service.ProcessAsync(new PersonalDetailsParams
            {
                IpdSerialNo = r.IpdSerialNo,
                IpdType = Normalize(r.IpdType),
                IpdTitle = Normalize(r.IpdTitle),
                IpdFirstName = Normalize(r.IpdFirstName),
                IpdMiddleName = Normalize(r.IpdMiddleName),
                IpdLastName = Normalize(r.IpdLastName),
                IpdDob = r.IpdDob,
                IpdSex = Normalize(r.IpdSex)?.ToUpperInvariant(),
                IpdMinorFlg = Normalize(r.IpdMinorFlg)?.ToUpperInvariant(),
                IpdEmail = Normalize(r.IpdEmail),
                IpdEmail2 = Normalize(r.IpdEmail2),
                IpdCountryBirth = Normalize(r.IpdCountryBirth),
                IpdNationality = Normalize(r.IpdNationality),
                IpdEnteredBy = client,
                IpdModifiedBy = client,
                DelFlag = Normalize(r.DelFlag)?.ToUpperInvariant(),
                IpdDesignation = Normalize(r.IpdDesignation),
                IpdAuthorizedPersonCd = Normalize(r.IpdAuthorizedPersonCd),
                IpdRelation = Normalize(r.IpdRelation),
                IpdUserId = Normalize(r.IpdUserId),
                IpdJhAlias = r.IpdJhAlias,
                PageCalling = r.PageCalling.Trim(),
                IpdUpdateIp = Normalize(r.IpdUpdateIp) ?? remoteIp,
                IpdUpdateChannel = Normalize(r.IpdUpdateChannel),
                IpdPoliticalConnet = Normalize(r.IpdPoliticalConnet),
                IpdUsPerson = Normalize(r.IpdUsPerson)?.ToUpperInvariant(),
                IpdTaxFilingCountry1 = Normalize(r.IpdTaxFilingCountry1),
                IpdTaxFilingCountryTin1 = Normalize(r.IpdTaxFilingCountryTin1),
                IpdFatcaClientsForm = Normalize(r.IpdFatcaClientsForm),
                IpdFatcaClntFrmRecdDt = r.IpdFatcaClntFrmRecdDt,
                IpdFatcaDeclrnAccptDt = r.IpdFatcaDeclrnAccptDt,
                IpdTaxFilingCountry2 = Normalize(r.IpdTaxFilingCountry2),
                IpdTaxFilingCountryTin2 = Normalize(r.IpdTaxFilingCountryTin2),
                IpdPlaceOfBirth = Normalize(r.IpdPlaceOfBirth),
                IpdFatcaSourceOfWealth = Normalize(r.IpdFatcaSourceOfWealth),
                IpdFatcaNatureOfBusiness = Normalize(r.IpdFatcaNatureOfBusiness),
                IpdFatcaIpAddress = Normalize(r.IpdFatcaIpAddress),
                IpdEmailRelation = Normalize(r.IpdEmailRelation)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
