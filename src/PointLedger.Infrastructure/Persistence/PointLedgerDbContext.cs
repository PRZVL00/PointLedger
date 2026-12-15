using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PointLedger.Application.Abstractions;
using PointLedger.Domain.Entities;

namespace PointLedger.Infrastructure.Persistence
{
    public class PointLedgerDbContext(DbContextOptions<PointLedgerDbContext> options) : DbContext(options), IAppDbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Wallet> Wallets => Set<Wallet>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>(e =>
            {
                e.Property(x => x.Username).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Username).IsUnique();
                e.Property(x => x.PasswordHash).IsRequired();
                e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(254).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.ContactNumber).HasMaxLength(11).IsRequired();
            });

            b.Entity<Wallet>(e =>
            {
               e.Property(x => x.RowVersion).IsRowVersion();
               e.HasIndex(x => x.UserId).IsUnique();
                e.HasOne(x => x.User).WithOne().HasForeignKey<Wallet>(x => x.UserId);
            });
        }
    }
}
