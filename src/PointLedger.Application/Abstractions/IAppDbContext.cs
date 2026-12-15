using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PointLedger.Domain.Entities;

namespace PointLedger.Application.Abstractions
{
    public interface IAppDbContext
    {
        DbSet<User> Users { get;  }
        DbSet<Wallet> Wallets { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
