using PointLedger.Domain.Enums;
using PointLedger.Domain.Exceptions;

namespace PointLedger.Domain.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public long Balance { get; private set; }
        public byte[] RowVersion { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }

        public LedgerEntry Earn(long amount, string? description = null, int? createdByUserId = null)
        {
            if (amount <= 0)
                throw new InvalidAmountException(amount);

            Balance += amount;

            return new LedgerEntry
            {
                WalletId = Id,
                Type = LedgerEntryType.Earn,
                Amount = amount,
                BalanceAfter = Balance,
                Description = description,
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }

        public LedgerEntry Spend(long amount, string? description = null, int? createdByUserId = null)
        {
            if (amount <= 0)
                throw new InvalidAmountException(amount);
            if (Balance < amount)
                throw new InsufficientPointsException(Balance, amount);

            Balance -= amount;
            return new LedgerEntry
            {
                WalletId = Id,
                Type = LedgerEntryType.Spend,
                Amount = amount,
                BalanceAfter = Balance,
                Description = description,
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }
    }

}
