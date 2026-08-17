using System;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.Entities;

namespace GtMotive.Estimate.Microservice.Infrastructure.Factories
{
    /// <summary>
    /// Factoría encargada de crear vehículos.
    /// </summary>
    public sealed class VehicleFactory : IVehicleFactory
    {
        /// <inheritdoc />
        public Vehicle NewVehicle(
            LicensePlate licensePlate,
            string brand,
            string model,
            ManufacturingDate manufacturingDate)
        {
            return new VehicleEntity(
                new VehicleId(Guid.NewGuid()),
                licensePlate,
                brand,
                model,
                manufacturingDate);
        }
    }
}
