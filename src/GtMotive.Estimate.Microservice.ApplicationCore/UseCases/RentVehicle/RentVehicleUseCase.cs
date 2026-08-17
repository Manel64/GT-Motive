using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Implementa el caso de uso para alquilar un vehículo.
    /// </summary>
    public sealed class RentVehicleUseCase : IRentVehicleUseCase
    {
        private readonly IRentVehicleOutputPort outputPort;
        private readonly IVehicleRepository vehicleRepository;
        private readonly IRentalRepository rentalRepository;
        private readonly IRentalFactory rentalFactory;
        private readonly IUnitOfWork unitOfWork;
        private readonly IDateTimeProvider dateTimeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Puerto de salida.</param>
        /// <param name="vehicleRepository">Repositorio de vehículos.</param>
        /// <param name="rentalRepository">Repositorio de alquileres.</param>
        /// <param name="rentalFactory">Factoría de alquileres.</param>
        /// <param name="unitOfWork">Unidad de trabajo.</param>
        /// <param name="dateTimeProvider">Proveedor de fecha y hora.</param>
        public RentVehicleUseCase(
            IRentVehicleOutputPort outputPort,
            IVehicleRepository vehicleRepository,
            IRentalRepository rentalRepository,
            IRentalFactory rentalFactory,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            this.outputPort = outputPort;
            this.vehicleRepository = vehicleRepository;
            this.rentalRepository = rentalRepository;
            this.rentalFactory = rentalFactory;
            this.unitOfWork = unitOfWork;
            this.dateTimeProvider = dateTimeProvider;
        }

        /// <inheritdoc />
        public async Task Execute(RentVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var vehicle = await vehicleRepository.GetBy(input.VehicleId);

            if (vehicle is null)
            {
                outputPort.NotFoundHandle(
                    "No se ha encontrado el vehículo solicitado.");

                return;
            }

            var hasActiveRental = await rentalRepository.HasActiveRental(
                input.PersonId);

            if (hasActiveRental)
            {
                throw new DomainException(
                    "La persona ya tiene un vehículo alquilado.");
            }

            vehicle.Rent();

            var rental = rentalFactory.NewRental(
                input.VehicleId,
                input.PersonId,
                dateTimeProvider.UtcNow);

            await rentalRepository.Add(rental);
            await vehicleRepository.Update(vehicle);
            await unitOfWork.Save();

            outputPort.StandardHandle(
                new RentVehicleOutput(rental));
        }
    }
}
