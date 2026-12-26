using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.NonIciciAccount;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class NonIciciAccountController : AppControllerBase
    {
        private readonly INonIciciAccountService _service;
        public NonIciciAccountController(INonIciciAccountService service) => _service = service;

        /// <summary>Calls SP_INFO_NONICICI_ACCT_INFO_EBA. Bank account, full name, and VPA are redacted from logs.</summary>
        [HttpPost("non-icici")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(NonIciciAccountResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NonIciciAccountResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> ProcessNonIciciAccount(
            [FromBody] Features.NonIciciAccount.NonIciciAccountRequest r,
            CancellationToken ct)
        {
            SetRecordLog("InaiSerialNo", r.InaiSerialNo);

            var client = HttpContext.Items["ApiClientName"] as string
                ?? throw new UnauthorizedAccessException("Authenticated API client identity is missing.");

            static string? Normalize(string? value) =>
                string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            var result = await _service.ProcessAsync(new NonIciciAccountParams
            {
                InaiSerialNo = r.InaiSerialNo,
                InaiBnkCode = r.InaiBnkCode,
                InaiBnkAccountNo = r.InaiBnkAccountNo.Trim(),
                InaiBnkBranchName = Normalize(r.InaiBnkBranchName),
                InaiType = Normalize(r.InaiType),
                InaiMicrCd = Normalize(r.InaiMicrCd),
                InaiDefaultAccountFlg = Normalize(r.InaiDefaultAccountFlg)?.ToUpperInvariant(),
                InaiActiveFlg = Normalize(r.InaiActiveFlg)?.ToUpperInvariant(),
                InaiTypeOfProofMi = Normalize(r.InaiTypeOfProofMi),
                InaiOtherRemarks = Normalize(r.InaiOtherRemarks),
                InaiAccTyp = Normalize(r.InaiAccTyp)?.ToUpperInvariant(),
                InaiIfscCd = Normalize(r.InaiIfscCd)?.ToUpperInvariant(),
                InaiEnteredBy = client,
                InaiModifiedBy = client,
                Mode = r.Mode.Trim().ToUpperInvariant(),
                Caller = r.Caller.Trim(),
                InaiCustFullName = Normalize(r.InaiCustFullName),
                InaiBankCity = Normalize(r.InaiBankCity),
                OldInaiBnkCode = r.OldInaiBnkCode,
                MandateFlag = Normalize(r.MandateFlag)?.ToUpperInvariant(),
                InaiVpa = Normalize(r.InaiVpa),
                InaiUpiStatus = Normalize(r.InaiUpiStatus),
                InaiNonMfMndtFlg = string.IsNullOrWhiteSpace(r.InaiNonMfMndtFlg) ? "N" : r.InaiNonMfMndtFlg.Trim().ToUpperInvariant()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
