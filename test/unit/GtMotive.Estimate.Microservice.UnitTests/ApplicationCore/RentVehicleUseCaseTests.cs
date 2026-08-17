using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore
{
    /// <summary>
    /// Pruebas unitarias del caso de uso de alquiler de vehículos.
    /// </summary>
    public sealed class RentVehicleUseCaseTests
    {
        /// <summary>
        /// Comprueba que una persona con un alquiler activo
        /// no pueda alquilar otro vehículo.
        /// </summary>
        /// <returns>Tarea que representa la ejecución asíncrona de la prueba.</returns>
        [Fact]
        public async Task ExecuteShouldThrowDomainExceptionWhenPersonHasActiveRental()
        {
            var vehicleId = new VehicleId(Guid.NewGuid());
            var personId = new PersonId("PERSON-001");

            var outputPort = new Mock<IRentVehicleOutputPort>();
            var vehicleRepository = new Mock<IVehicleRepository>();
            var rentalRepository = new Mock<IRentalRepository>();
            var rentalFactory = new Mock<IRentalFactory>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var dateTimeProvider = new Mock<IDateTimeProvider>();
            var vehicle = new Mock<Vehicle>();

            vehicleRepository
                .Setup(repository => repository.GetBy(vehicleId))
                .ReturnsAsync(vehicle.Object);

            rentalRepository
                .Setup(repository => repository.HasActiveRental(personId))
                .ReturnsAsync(true);

            var useCase = new RentVehicleUseCase(
                outputPort.Object,
                vehicleRepository.Object,
                rentalRepository.Object,
                rentalFactory.Object,
                unitOfWork.Object,
                dateTimeProvider.Object);

            var input = new RentVehicleInput(
                vehicleId,
                personId);

            Func<Task> action = () => useCase.Execute(input);

            await action.Should()
                .ThrowAsync<DomainException>()
                .WithMessage(
                    "La persona ya tiene un vehículo alquilado.");

            rentalFactory.Verify(
                factory => factory.NewRental(
                    It.IsAny<VehicleId>(),
                    It.IsAny<PersonId>(),
                    It.IsAny<DateTimeOffset>()),
                Times.Never);

            rentalRepository.Verify(
                repository => repository.Add(It.IsAny<Rental>()),
                Times.Never);

            vehicleRepository.Verify(
                repository => repository.Update(It.IsAny<Vehicle>()),
                Times.Never);

            unitOfWork.Verify(
                unit => unit.Save(),
                Times.Never);

            outputPort.Verify(
                output => output.StandardHandle(
                    It.IsAny<RentVehicleOutput>()),
                Times.Never);
        }
    }
}
