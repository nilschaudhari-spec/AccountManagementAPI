using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.Business.Features.NameDob;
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
    public sealed class NameDobController : AppControllerBase
    {
        private readonly INameDobService _service;
        public NameDobController(INameDobService service) => _service = service;

        /// <summary>Calls SP_GET_NAME_DOB. PAN is sent in the body (never in the URL, so it stays out of access logs).</summary>
        [HttpPost("name-dob")]
        [EnableRateLimiting("strict")]   // limits PAN enumeration
        [ProducesResponseType(typeof(NameDobResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NameDobResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetNameDob([FromBody] Features.NameDob.NameDobRequest r, CancellationToken ct)
        {
            SetRecordLog("SerialNo", r.SerialNo);

            var result = await _service.GetAsync(new NameDobParams
            {
                SerialNo = r.SerialNo,
                MatchAcc = string.IsNullOrWhiteSpace(r.MatchAcc) ? null : r.MatchAcc.Trim(),
                PanNo = string.IsNullOrWhiteSpace(r.PanNo) ? null : r.PanNo.Trim().ToUpperInvariant(),
                Caller = r.Caller.Trim()
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
