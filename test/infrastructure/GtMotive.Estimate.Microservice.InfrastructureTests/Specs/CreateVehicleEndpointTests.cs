using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Specs
{
    /// <summary>
    /// Pruebas de infraestructura del endpoint de creación de vehículos.
    /// </summary>
    public sealed class CreateVehicleEndpointTests : InfrastructureTestBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleEndpointTests"/> class.
        /// </summary>
        /// <param name="fixture">Servidor de pruebas utilizado por la prueba.</param>
        public CreateVehicleEndpointTests(
            GenericInfrastructureTestServerFixture fixture)
            : base(fixture)
        {
        }

        /// <summary>
        /// Comprueba que una petición con un modelo inválido devuelve Bad Request.
        /// </summary>
        /// <returns>Tarea que representa la ejecución asíncrona de la prueba.</returns>
        [Fact]
        public async Task PostVehicleShouldReturnBadRequestWhenModelIsInvalid()
        {
            using var client = Fixture.Server.CreateClient();

            var request = new CreateVehicleRequest
            {
                LicensePlate = string.Empty,
                Brand = string.Empty,
                Model = string.Empty,
                ManufacturingDate = DateTime.UtcNow,
            };

            var response = await client.PostAsJsonAsync(
                "/api/vehicles",
                request);

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }
    }
}
