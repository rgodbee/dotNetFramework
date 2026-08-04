using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Moq;
using TemperatureConversion.Api.Controllers;
using TemperatureConversion.Api.Services;
using Xunit;

namespace TemperatureConversion.UnitTests.Controllers
{
    public class TemperatureControllerTests
    {
        private readonly Mock<ITemperatureConversionService> _serviceMock = new Mock<ITemperatureConversionService>();

        private TemperatureController CreateController()
        {
            return new TemperatureController(_serviceMock.Object)
            {
                Request = new HttpRequestMessage(HttpMethod.Get, "http://localhost/api/temperature/convert"),
                Configuration = new HttpConfiguration()
            };
        }

        [Fact]
        public async Task Convert_ValidFahrenheitValue_ReturnsOkWithConvertedValue()
        {
            _serviceMock
                .Setup(s => s.Convert(212m, TemperatureScale.Fahrenheit))
                .Returns(new ConversionResult
                {
                    InputValue = 212m,
                    FromScale = TemperatureScale.Fahrenheit,
                    OutputValue = 100m,
                    ToScale = TemperatureScale.Celsius
                });

            var controller = CreateController();

            var response = await controller.Convert("212", "F").ExecuteAsync(CancellationToken.None);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            _serviceMock.Verify(s => s.Convert(212m, TemperatureScale.Fahrenheit), Times.Once);
        }

        [Fact]
        public async Task Convert_LowercaseScale_IsAccepted()
        {
            _serviceMock
                .Setup(s => s.Convert(It.IsAny<decimal>(), TemperatureScale.Celsius))
                .Returns(new ConversionResult
                {
                    InputValue = 0m,
                    FromScale = TemperatureScale.Celsius,
                    OutputValue = 32m,
                    ToScale = TemperatureScale.Fahrenheit
                });

            var controller = CreateController();

            var response = await controller.Convert("0", "c").ExecuteAsync(CancellationToken.None);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Convert_NonNumericValue_ReturnsBadRequest()
        {
            var controller = CreateController();

            var response = await controller.Convert("not-a-number", "F").ExecuteAsync(CancellationToken.None);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _serviceMock.Verify(s => s.Convert(It.IsAny<decimal>(), It.IsAny<TemperatureScale>()), Times.Never);
        }

        [Fact]
        public async Task Convert_InvalidScale_ReturnsBadRequest()
        {
            var controller = CreateController();

            var response = await controller.Convert("100", "K").ExecuteAsync(CancellationToken.None);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _serviceMock.Verify(s => s.Convert(It.IsAny<decimal>(), It.IsAny<TemperatureScale>()), Times.Never);
        }
    }
}
