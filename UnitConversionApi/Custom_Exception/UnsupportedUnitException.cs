namespace UnitConversionApi.Exceptions;

public class UnsupportedUnitException : Exception
{
    public UnsupportedUnitException(string message)
        : base(message)
    {
    }
}