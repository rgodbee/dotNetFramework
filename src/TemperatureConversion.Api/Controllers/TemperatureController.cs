using System;
using System.Globalization;
using System.Net;
using System.Web.Http;
using TemperatureConversion.Api.Models;
using TemperatureConversion.Api.Services;

namespace TemperatureConversion.Api.Controllers
{
    public class TemperatureController : ApiController
    {
        private readonly ITemperatureConversionService _conversionService;

        public TemperatureController() : this(new TemperatureConversionService())
        {
        }

        public TemperatureController(ITemperatureConversionService conversionService)
        {
            _conversionService = conversionService;
        }

        [HttpGet]
        [Route("api/temperature/convert")]
        public IHttpActionResult Convert(string value, string from)
        {
            if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var numericValue))
            {
                return Content(HttpStatusCode.BadRequest, new ErrorResponse("'value' must be a numeric temperature."));
            }

            TemperatureScale fromScale;
            if (string.Equals(from, "F", StringComparison.OrdinalIgnoreCase))
            {
                fromScale = TemperatureScale.Fahrenheit;
            }
            else if (string.Equals(from, "C", StringComparison.OrdinalIgnoreCase))
            {
                fromScale = TemperatureScale.Celsius;
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, new ErrorResponse("'from' must be 'F' or 'C'."));
            }

            var result = _conversionService.Convert(numericValue, fromScale);

            return Ok(new ConversionResponse
            {
                InputValue = result.InputValue,
                FromScale = ScaleCode(result.FromScale),
                OutputValue = result.OutputValue,
                ToScale = ScaleCode(result.ToScale)
            });
        }

        private static string ScaleCode(TemperatureScale scale)
        {
            return scale == TemperatureScale.Fahrenheit ? "F" : "C";
        }
    }
}
