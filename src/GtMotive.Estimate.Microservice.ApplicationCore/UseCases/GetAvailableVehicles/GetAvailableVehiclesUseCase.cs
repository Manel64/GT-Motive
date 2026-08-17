using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Implementa el caso de uso para obtener los vehículos disponibles.
    /// </summary>
    public sealed class GetAvailableVehiclesUseCase :
        IGetAvailableVehiclesUseCase
    {
        private readonly IGetAvailableVehiclesOutputPort outputPort;
        private readonly IVehicleRepository vehicleRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAvailableVehiclesUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Puerto de salida.</param>
        /// <param name="vehicleRepository">Repositorio de vehículos.</param>
        public GetAvailableVehiclesUseCase(
            IGetAvailableVehiclesOutputPort outputPort,
            IVehicleRepository vehicleRepository)
        {
            this.outputPort = outputPort;
            this.vehicleRepository = vehicleRepository;
        }

        /// <inheritdoc />
        public async Task Execute(GetAvailableVehiclesInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var vehicles = await vehicleRepository.GetAvailable();

            var output = new GetAvailableVehiclesOutput(vehicles);

            outputPort.StandardHandle(output);
        }
    }
}
