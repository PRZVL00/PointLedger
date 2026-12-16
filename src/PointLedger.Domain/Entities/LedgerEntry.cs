using PointLedger.Domain.Enums;

namespace PointLedger.Domain.Entities
{
    public class LedgerEntry
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        public Wallet Wallet { get; set; } = null!;
        public LedgerEntryType Type { get; set; }
        public long Amount { get; set; }
        public long BalanceAfter { get; set; }
        public string? Description { get; set; }
        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
    }
}
