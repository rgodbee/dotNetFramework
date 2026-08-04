namespace TemperatureConversion.Api.Services
{
    public class ConversionResult
    {
        public decimal InputValue { get; set; }
        public TemperatureScale FromScale { get; set; }
        public decimal OutputValue { get; set; }
        public TemperatureScale ToScale { get; set; }
    }
}
