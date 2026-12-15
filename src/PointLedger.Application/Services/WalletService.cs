using Microsoft.EntityFrameworkCore;
using PointLedger.Application.Abstractions;
using PointLedger.Application.Dtos;
using PointLedger.Application.Exceptions;
using PointLedger.Domain.Entities;

namespace PointLedger.Application.Services
{
    public class WalletService(IAppDbContext db) : IWalletService
    {
        public async Task<MemberDto> CreateMemberAsync(CreateMemberRequest request, CancellationToken ct)
        {
            var username = request.Username.Trim();
            var email = request.Email.Trim().ToLowerInvariant();

            var duplicateUser = await db.Users.AnyAsync(u => u.Username == username, ct);
            var duplicateEmail = await db.Users.AnyAsync(u => u.Email == email, ct);

            if (duplicateUser)
                throw new DuplicateMemberException("username", username);
            if (duplicateEmail)
                throw new DuplicateMemberException("email", email);

            var now = DateTimeOffset.UtcNow;
            var user = new User
            {
                Username = username,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                ContactNumber = request.ContactNumber.Trim(),
                PasswordHash = "hashed_password", // In a real application, you would hash the password
                IsActive = true,
                CreatedAt = now
            };

            var wallet = new Wallet { User = user, Balance = 0, CreatedAt = now };

            db.Wallets.Add(wallet);
            await db.SaveChangesAsync(ct);

            return new MemberDto(user.Id, wallet.Id, user.Username, wallet.Balance);
        }

        public async Task<WalletDto?> GetWalletAsync(int id, CancellationToken ct)
        {
            return await db.Wallets
                .Where(w => w.Id == id)
                .Select(w => new WalletDto(w.Id, w.UserId, w.Balance))
                .FirstOrDefaultAsync(ct);
        }
    }
}