namespace UnitConversionApi.Converters;

public class WeightConverter : IUnitConverter
{
    private readonly Dictionary<string, double> _factors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "kilogram", 1 },
            { "gram", 0.001 },
            { "pound", 0.45359237 }
        };

    public bool CanConvert(string fromUnit, string toUnit)
    {
        return _factors.ContainsKey(fromUnit)
            && _factors.ContainsKey(toUnit);
    }

    public double Convert(double value, string fromUnit, string toUnit)
    {
        double kilograms = value * _factors[fromUnit];

        return kilograms / _factors[toUnit];
    }
}