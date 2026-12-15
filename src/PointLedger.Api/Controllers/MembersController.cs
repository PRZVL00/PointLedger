using Microsoft.AspNetCore.Mvc;
using PointLedger.Application.Dtos;
using PointLedger.Application.Exceptions;
using PointLedger.Application.Services;

namespace PointLedger.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController(IWalletService service) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<MemberDto>> Create(CreateMemberRequest request, CancellationToken ct)
        {
            try
            {
                var member = await service.CreateMemberAsync(request, ct);
                return CreatedAtAction("Get", "Wallets", new { id = member.WalletId }, member);
            }
            catch (DuplicateMemberException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
