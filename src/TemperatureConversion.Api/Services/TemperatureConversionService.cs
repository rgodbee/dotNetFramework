using System;

namespace TemperatureConversion.Api.Services
{
    public class TemperatureConversionService : ITemperatureConversionService
    {
        public ConversionResult Convert(decimal value, TemperatureScale fromScale)
        {
            decimal outputValue;
            TemperatureScale toScale;

            if (fromScale == TemperatureScale.Fahrenheit)
            {
                outputValue = Math.Round((value - 32m) * 5m / 9m, 2, MidpointRounding.AwayFromZero);
                toScale = TemperatureScale.Celsius;
            }
            else
            {
                outputValue = Math.Round(value * 9m / 5m + 32m, 2, MidpointRounding.AwayFromZero);
                toScale = TemperatureScale.Fahrenheit;
            }

            return new ConversionResult
            {
                InputValue = value,
                FromScale = fromScale,
                OutputValue = outputValue,
                ToScale = toScale
            };
        }
    }
}
