using System;
using System.Collections.Generic;
using System.Text;
using PointLedger.Domain.Entities;  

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
