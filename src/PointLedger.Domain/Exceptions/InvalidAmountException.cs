namespace PointLedger.Application.Exceptions
{
    public class InvalidAmountException(decimal amount) : Exception($"The amount '{amount}' is invalid. It must be a positive value.");

}
