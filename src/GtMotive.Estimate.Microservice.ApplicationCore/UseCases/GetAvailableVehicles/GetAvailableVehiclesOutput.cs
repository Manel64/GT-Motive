using System.Collections.Generic;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Representa la salida del caso de uso para obtener vehículos disponibles.
    /// </summary>
    public sealed class GetAvailableVehiclesOutput : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GetAvailableVehiclesOutput"/> class.
        /// </summary>
        /// <param name="vehicles">Vehículos disponibles.</param>
        public GetAvailableVehiclesOutput(
            IReadOnlyCollection<Vehicle> vehicles)
        {
            Vehicles = vehicles;
        }

        /// <summary>
        /// Gets la colección de vehículos disponibles.
        /// </summary>
        public IReadOnlyCollection<Vehicle> Vehicles { get; }
    }
}
