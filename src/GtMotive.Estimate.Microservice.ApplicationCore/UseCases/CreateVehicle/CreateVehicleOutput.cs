using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Representa la salida del caso de uso de creación de vehículos.
    /// </summary>
    public sealed class CreateVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleOutput"/> class.
        /// </summary>
        /// <param name="vehicle">Vehículo creado.</param>
        public CreateVehicleOutput(Vehicle vehicle)
        {
            Vehicle = vehicle;
        }

        /// <summary>
        /// Gets el vehículo creado.
        /// </summary>
        public Vehicle Vehicle { get; }
    }
}
