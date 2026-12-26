using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.API.Shared.Extensions;
using AccountManagementService.Business.Features.OnlineProductUpgrade;
using AccountManagementService.CrossCutting;
using AccountManagementService.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    [Produces("application/json")]
    public sealed class OnlineProductUpgradeController : AppControllerBase
    {
        private readonly IOnlineProductUpgradeService _service;
        public OnlineProductUpgradeController(IOnlineProductUpgradeService service) => _service = service;

        /// <summary>Calls SP_ONLINE_PRODUCT_UPGRADE. Returns { usrCategory, newUsrCategory, success, statusFlag, errorMessage }.</summary>
        [HttpPost("online-upgrade")]
        [EnableRateLimiting(SecurityExtensions.StrictPolicy)]
        [ProducesResponseType(typeof(OnlineProductUpgradeResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OnlineProductUpgradeResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Upgrade(
            [FromBody] Features.OnlineProductUpgrade.OnlineProductUpgradeRequest r,
            CancellationToken ct)
        {
            SetRecordLog("UsrCategory", r.UsrCategory);

            static string UpperFlag(string? s) =>
                string.IsNullOrWhiteSpace(s) ? "N" : s.Trim().ToUpperInvariant();

            var result = await _service.UpgradeAsync(new OnlineProductUpgradeParams
            {
                UsrCategory = r.UsrCategory,
                MatchAccount = r.MatchAccount.Trim(),
                EqFlg = UpperFlag(r.EqFlg),
                MfFlg = UpperFlag(r.MfFlg),
                FnoFlg = UpperFlag(r.FnoFlg),
                CommFlg = UpperFlag(r.CommFlg),
                PosFlg = UpperFlag(r.PosFlg),
                IpoFlg = UpperFlag(r.IpoFlg),
                InsFlg = UpperFlag(r.InsFlg),
                LoansFlg = UpperFlag(r.LoansFlg),
                CdxFlg = UpperFlag(r.CdxFlg),
                FiFlg = UpperFlag(r.FiFlg),
                NpsFlg = UpperFlag(r.NpsFlg)
            }, ct);

            return result.Success ? Ok(result) : UnprocessableEntity(result);
        }
    }
}
