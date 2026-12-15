using PointLedger.Application.Dtos;

namespace PointLedger.Application.Services
{
    public interface IWalletService
    {
        Task<MemberDto> CreateMemberAsync(CreateMemberRequest request, CancellationToken ct);
        Task<WalletDto?> GetWalletAsync(int id, CancellationToken ct);
    }
}
