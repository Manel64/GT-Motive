using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Implementa el caso de uso para devolver un vehículo alquilado.
    /// </summary>
    public sealed class ReturnVehicleUseCase : IReturnVehicleUseCase
    {
        private readonly IReturnVehicleOutputPort outputPort;
        private readonly IRentalRepository rentalRepository;
        private readonly IVehicleRepository vehicleRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IDateTimeProvider dateTimeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Puerto de salida.</param>
        /// <param name="rentalRepository">Repositorio de alquileres.</param>
        /// <param name="vehicleRepository">Repositorio de vehículos.</param>
        /// <param name="unitOfWork">Unidad de trabajo.</param>
        /// <param name="dateTimeProvider">Proveedor de fecha y hora.</param>
        public ReturnVehicleUseCase(
            IReturnVehicleOutputPort outputPort,
            IRentalRepository rentalRepository,
            IVehicleRepository vehicleRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            this.outputPort = outputPort;
            this.rentalRepository = rentalRepository;
            this.vehicleRepository = vehicleRepository;
            this.unitOfWork = unitOfWork;
            this.dateTimeProvider = dateTimeProvider;
        }

        /// <inheritdoc />
        public async Task Execute(ReturnVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var rental = await rentalRepository.GetBy(input.RentalId);

            if (rental is null)
            {
                outputPort.NotFoundHandle(
                    "No se ha encontrado el alquiler solicitado.");

                return;
            }

            var vehicle = await vehicleRepository.GetBy(rental.VehicleId);

            if (vehicle is null)
            {
                outputPort.NotFoundHandle(
                    "No se ha encontrado el vehículo asociado al alquiler.");

                return;
            }

            rental.Return(dateTimeProvider.UtcNow);

            vehicle.Return();

            await rentalRepository.Update(rental);
            await vehicleRepository.Update(vehicle);

            await unitOfWork.Save();

            outputPort.StandardHandle(
                new ReturnVehicleOutput(rental));
        }
    }
}
