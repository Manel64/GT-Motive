using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence.InMemory
{
    /// <summary>
    /// Implementación en memoria del repositorio de vehículos.
    /// </summary>
    public sealed class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<VehicleId, Vehicle> vehicles = new();

        /// <inheritdoc />
        public Task Add(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            return !vehicles.TryAdd(vehicle.Id, vehicle)
                ? throw new InvalidOperationException(
                    "Ya existe un vehículo con el mismo identificador.")
                : Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task<Vehicle> GetBy(VehicleId vehicleId)
        {
            vehicles.TryGetValue(vehicleId, out var vehicle);

            return Task.FromResult(vehicle);
        }

        /// <inheritdoc />
        public Task<IReadOnlyCollection<Vehicle>> GetAvailable()
        {
            IReadOnlyCollection<Vehicle> availableVehicles = vehicles
                .Values
                .Where(vehicle => vehicle.IsAvailable)
                .ToArray();

            return Task.FromResult(availableVehicles);
        }

        /// <inheritdoc />
        public Task Update(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            if (!vehicles.ContainsKey(vehicle.Id))
            {
                throw new InvalidOperationException(
                    "No se puede actualizar un vehículo que no existe.");
            }

            vehicles[vehicle.Id] = vehicle;

            return Task.CompletedTask;
        }
    }
}
