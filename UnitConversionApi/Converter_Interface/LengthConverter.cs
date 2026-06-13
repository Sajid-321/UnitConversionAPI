namespace UnitConversionApi.Converters
{
    public class LengthConverter : IUnitConverter
    {
        private readonly Dictionary<string, double> _factors =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "meter", 1 },
                { "kilometer", 1000 },
                { "feet", 0.3048 },
                { "inch", 0.0254 }
            };

        public bool CanConvert(string fromUnit, string toUnit)
        {
            return _factors.ContainsKey(fromUnit)
                && _factors.ContainsKey(toUnit);
        }

        public double Convert(double value, string fromUnit, string toUnit)
        {
            double meters = value * _factors[fromUnit];

            return meters / _factors[toUnit];
        }
    }
}