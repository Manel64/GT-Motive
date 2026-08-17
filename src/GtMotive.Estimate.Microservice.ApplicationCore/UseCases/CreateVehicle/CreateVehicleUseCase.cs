using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Implementa el caso de uso para crear un nuevo vehículo en la flota.
    /// </summary>
    public sealed class CreateVehicleUseCase : ICreateVehicleUseCase
    {
        private readonly ICreateVehicleOutputPort outputPort;
        private readonly IVehicleFactory vehicleFactory;
        private readonly IVehicleRepository vehicleRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IDateTimeProvider dateTimeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Puerto de salida.</param>
        /// <param name="vehicleFactory">Factoría de vehículos.</param>
        /// <param name="vehicleRepository">Repositorio de vehículos.</param>
        /// <param name="unitOfWork">Unidad de trabajo.</param>
        /// <param name="dateTimeProvider">Proveedor de fecha y hora.</param>
        public CreateVehicleUseCase(
            ICreateVehicleOutputPort outputPort,
            IVehicleFactory vehicleFactory,
            IVehicleRepository vehicleRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            this.outputPort = outputPort;
            this.vehicleFactory = vehicleFactory;
            this.vehicleRepository = vehicleRepository;
            this.unitOfWork = unitOfWork;
            this.dateTimeProvider = dateTimeProvider;
        }

        /// <inheritdoc />
        public async Task Execute(CreateVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var currentDate = DateOnly.FromDateTime(
                dateTimeProvider.UtcNow.UtcDateTime);

            input.ManufacturingDate.EnsureEligibleForFleet(currentDate);

            var vehicle = vehicleFactory.NewVehicle(
                input.LicensePlate,
                input.Brand,
                input.Model,
                input.ManufacturingDate);

            await vehicleRepository.Add(vehicle);
            await unitOfWork.Save();

            var output = new CreateVehicleOutput(vehicle);

            outputPort.StandardHandle(output);
        }
    }
}
