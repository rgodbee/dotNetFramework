namespace TemperatureConversion.Api.Models
{
    public class ConversionResponse
    {
        public decimal InputValue { get; set; }
        public string FromScale { get; set; }
        public decimal OutputValue { get; set; }
        public string ToScale { get; set; }
    }
}
