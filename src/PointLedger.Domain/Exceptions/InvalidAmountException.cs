namespace PointLedger.Domain.Exceptions
{
    public class InvalidAmountException(long amount) : Exception($"The amount '{amount}' is invalid. It must be a positive value.");

}
