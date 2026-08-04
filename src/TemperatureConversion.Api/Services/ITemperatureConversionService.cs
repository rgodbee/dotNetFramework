namespace TemperatureConversion.Api.Services
{
    public interface ITemperatureConversionService
    {
        ConversionResult Convert(decimal value, TemperatureScale fromScale);
    }
}
