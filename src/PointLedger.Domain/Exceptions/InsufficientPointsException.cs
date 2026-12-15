namespace PointLedger.Application.Exceptions
{
    public class InsufficientPointsException(long availablePoints, long requestedPoints) : Exception($"Insufficient points. Available: {availablePoints}, Requested: {requestedPoints}");
}
