using Microsoft.AspNetCore.Mvc;
using PointLedger.Application.Dtos;
using PointLedger.Application.Services;

namespace PointLedger.Api.Controllers
{
    [ApiController]
    [Route("api/wallets")]

    public class WalletsController(IWalletService service) : ControllerBase
    {
        [HttpGet("{id:int}")]
        public async Task<ActionResult<WalletDto>> Get(int id, CancellationToken ct)
        {
            var wallet = await service.GetWalletAsync(id, ct);
            return wallet is null ? NotFound() : Ok(wallet);
        }
    }
}