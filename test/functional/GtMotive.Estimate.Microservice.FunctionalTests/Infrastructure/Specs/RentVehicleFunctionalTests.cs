using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs
{
    public sealed class RentVehicleFunctionalTests : FunctionalTestBase
    {
        public RentVehicleFunctionalTests(
            CompositionRootTestFixture fixture)
            : base(fixture)
        {
        }

        [Fact]
        public async Task RentVehicleShouldCreateActiveRentalAndMarkVehicleAsUnavailable()
        {
            var vehicleId = Guid.Empty;
            var personId = new PersonId("PERSON-001");

            await Fixture
                .UsingHandlerForRequestResponse<CreateVehicleRequest, IWebApiPresenter>(
                    async handler =>
                    {
                        var request = new CreateVehicleRequest
                        {
                            LicensePlate = "1234ABC",
                            Brand = "Opel",
                            Model = "Corsa",
                            ManufacturingDate = DateTime.UtcNow.AddYears(-1),
                        };

                        var presenter = await handler.Handle(
                            request,
                            CancellationToken.None);

                        var result = presenter.ActionResult
                            .Should()
                            .BeOfType<ObjectResult>()
                            .Subject;

                        result.StatusCode.Should()
                            .Be(StatusCodes.Status201Created);

                        var response = result.Value
                            .Should()
                            .BeOfType<CreateVehicleResponse>()
                            .Subject;

                        vehicleId = response.Id;
                    });

            await Fixture
                .UsingHandlerForRequestResponse<RentVehicleRequest, IWebApiPresenter>(
                    async handler =>
                    {
                        var request = new RentVehicleRequest
                        {
                            VehicleId = vehicleId,
                            PersonId = personId.ToString(),
                        };

                        var presenter = await handler.Handle(
                            request,
                            CancellationToken.None);

                        var result = presenter.ActionResult
                            .Should()
                            .BeOfType<ObjectResult>()
                            .Subject;

                        result.StatusCode.Should()
                            .Be(StatusCodes.Status201Created);

                        var response = result.Value
                            .Should()
                            .BeOfType<RentVehicleResponse>()
                            .Subject;

                        response.VehicleId.Should().Be(vehicleId);
                        response.PersonId.Should().Be(personId.ToString());
                        response.IsActive.Should().BeTrue();
                    });

            await Fixture.UsingRepository<IVehicleRepository>(
                async repository =>
                {
                    var vehicle = await repository.GetBy(
                        new VehicleId(vehicleId));

                    vehicle.Should().NotBeNull();
                    vehicle.IsAvailable.Should().BeFalse();
                });

            await Fixture.UsingRepository<IRentalRepository>(
                async repository =>
                {
                    var hasActiveRental =
                        await repository.HasActiveRental(personId);

                    hasActiveRental.Should().BeTrue();
                });
        }
    }
}
