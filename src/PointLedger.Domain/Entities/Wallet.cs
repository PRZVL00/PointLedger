using PointLedger.Domain.Enums;
using PointLedger.Domain.Exceptions;

namespace PointLedger.Domain.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public long Balance { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
    }

}
