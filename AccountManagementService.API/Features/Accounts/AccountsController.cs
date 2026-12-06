using AccountManagementService.API.Shared.Attributes;
using AccountManagementService.Business.Features.Accounts;
using AccountManagementService.CrossCutting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AccountManagementService.API.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    [RequireApiKey("Client_NSE", "Client_BSE")]
    public sealed class AccountsController : AppControllerBase
    {
        private readonly IAccountService _accounts;
        public AccountsController(IAccountService accounts) => _accounts = accounts;

        // {id:long:min(1)} - route constraint rejects non-numeric / non-positive ids before the action runs.
        [HttpGet("{id:long:min(1)}")]
        [EnableRateLimiting("strict")]
        public async Task<IActionResult> Get(long id, CancellationToken ct)
        {
            SetRecordLog("AccountId", id);
            return Ok(await _accounts.GetAsync(id, ct));
        }

        [HttpPost]
        [EnableRateLimiting("strict")]
        public async Task<IActionResult> Create([FromBody] Features.Accounts.CreateAccountRequest request, CancellationToken ct)
        {
            var id = await _accounts.CreateAsync(request.HolderName, request.OpeningBalance, ct);
            return CreatedAtAction(nameof(Get), new { id }, new { accountId = id });
        }
    }
}
