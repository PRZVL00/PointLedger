using Newtonsoft.Json.Bson;
using PointLedger.Domain.Entities;
using PointLedger.Domain.Exceptions;

namespace PointLedger.UnitTests
{
    public class WalletTests
    {
        [Fact]
        public void Earn_ValidAmount_IncreasesBalance()
        {
            var wallet = new Wallet { Id = 1 };

            wallet.Earn(100);

            Assert.Equal(100, wallet.Balance);
        }

        [Fact]
        public void Spend_MoreThanBalance_Throws_AndBalanceUnchanged()
        {
            var wallet = new Wallet { Id = 1 };
            wallet.Earn(50);
            Assert.Throws<InsufficientPointsException>(() => wallet.Spend(80));

            Assert.Equal(50, wallet.Balance);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Earn_ZeroOrNegative_Throws(long amount)
        {
            var wallet = new Wallet { Id = 1 };

            Assert.Throws<InvalidAmountException>(() => wallet.Earn(amount));
        }
    }
}
