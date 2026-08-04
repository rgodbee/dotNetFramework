using System.Web.Http;
using Swashbuckle.Application;

namespace TemperatureConversion.Api
{
    public static class SwaggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config
                .EnableSwagger(c => c.SingleApiVersion("v1", "Temperature Conversion API"))
                .EnableSwaggerUi();
        }
    }
}
