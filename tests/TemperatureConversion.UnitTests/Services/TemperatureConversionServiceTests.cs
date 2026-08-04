using TemperatureConversion.Api.Services;
using Xunit;

namespace TemperatureConversion.UnitTests.Services
{
    public class TemperatureConversionServiceTests
    {
        private readonly TemperatureConversionService _sut = new TemperatureConversionService();

        [Theory]
        [InlineData(212, 100)]
        [InlineData(32, 0)]
        [InlineData(98.6, 37)]
        [InlineData(-40, -40)]
        public void Convert_FahrenheitToCelsius_ReturnsExpected(double fahrenheit, double expectedCelsius)
        {
            var result = _sut.Convert((decimal)fahrenheit, TemperatureScale.Fahrenheit);

            Assert.Equal(TemperatureScale.Celsius, result.ToScale);
            Assert.Equal((decimal)expectedCelsius, result.OutputValue);
        }

        [Theory]
        [InlineData(100, 212)]
        [InlineData(0, 32)]
        [InlineData(37, 98.6)]
        [InlineData(-40, -40)]
        public void Convert_CelsiusToFahrenheit_ReturnsExpected(double celsius, double expectedFahrenheit)
        {
            var result = _sut.Convert((decimal)celsius, TemperatureScale.Celsius);

            Assert.Equal(TemperatureScale.Fahrenheit, result.ToScale);
            Assert.Equal((decimal)expectedFahrenheit, result.OutputValue);
        }

        [Fact]
        public void Convert_RoundsToTwoDecimalPlaces()
        {
            var result = _sut.Convert(70m, TemperatureScale.Fahrenheit);

            Assert.Equal(21.11m, result.OutputValue);
        }

        [Fact]
        public void Convert_RoundTrip_ReturnsOriginalValue()
        {
            var toCelsius = _sut.Convert(98.6m, TemperatureScale.Fahrenheit);
            var backToFahrenheit = _sut.Convert(toCelsius.OutputValue, TemperatureScale.Celsius);

            Assert.Equal(98.6m, backToFahrenheit.OutputValue);
        }

        [Fact]
        public void Convert_SetsInputValueAndFromScaleOnResult()
        {
            var result = _sut.Convert(100m, TemperatureScale.Celsius);

            Assert.Equal(100m, result.InputValue);
            Assert.Equal(TemperatureScale.Celsius, result.FromScale);
        }
    }
}
