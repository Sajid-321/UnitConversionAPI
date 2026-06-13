using UnitConversionApi.Converters;
using UnitConversionApi.Exceptions;
using UnitConversionApi.Services.Interfaces;

namespace UnitConversionApi.Services;

public class ConversionService : IConversionService
{
    private readonly IEnumerable<IUnitConverter> _converters;

    public ConversionService(
        IEnumerable<IUnitConverter> converters)
    {
        _converters = converters;
    }

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        var converter = _converters.FirstOrDefault(
            x => x.CanConvert(fromUnit, toUnit));

        if (converter == null)
        {
            throw new UnsupportedUnitException(
                $"Conversion from {fromUnit} to {toUnit} is not supported.");
        }

        return converter.Convert(
            value,
            fromUnit,
            toUnit);
    }
}