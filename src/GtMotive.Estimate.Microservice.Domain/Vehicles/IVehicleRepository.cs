using System.Collections.Generic;
using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Define las operaciones de persistencia de vehículos.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Añade un vehículo a la flota.
        /// </summary>
        /// <param name="vehicle">Vehículo que se va a añadir.</param>
        /// <returns>Tarea que representa la operación asíncrona.</returns>
        Task Add(Vehicle vehicle);

        /// <summary>
        /// Obtiene un vehículo por su identificador.
        /// </summary>
        /// <param name="vehicleId">Identificador del vehículo.</param>
        /// <returns>Vehículo encontrado.</returns>
        Task<Vehicle> GetBy(VehicleId vehicleId);

        /// <summary>
        /// Obtiene los vehículos disponibles para alquiler.
        /// </summary>
        /// <returns>Colección de vehículos disponibles.</returns>
        Task<IReadOnlyCollection<Vehicle>> GetAvailable();

        /// <summary>
        /// Actualiza el estado de un vehículo.
        /// </summary>
        /// <param name="vehicle">Vehículo que se va a actualizar.</param>
        /// <returns>Tarea que representa la operación asíncrona.</returns>
        Task Update(Vehicle vehicle);
    }
}
