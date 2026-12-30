namespace AssetTrackingSystem.Exceptions;

// Thrown when data is invalid (empty brand, future date, wrong price, empty search text...)
public class ValidationException : Exception
{
    public ValidationException()
        : base("Invalid asset.") { }

    public ValidationException(string message)
        : base(message) { }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException) { }
}
