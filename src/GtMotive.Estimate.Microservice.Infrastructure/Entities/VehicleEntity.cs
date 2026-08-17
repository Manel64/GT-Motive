using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Infrastructure.Entities
{
    /// <summary>
    /// Implementación concreta de un vehículo de la flota.
    /// </summary>
    internal sealed class VehicleEntity : Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleEntity"/> class.
        /// </summary>
        /// <param name="id">Identificador del vehículo.</param>
        /// <param name="licensePlate">Matrícula del vehículo.</param>
        /// <param name="brand">Marca del vehículo.</param>
        /// <param name="model">Modelo del vehículo.</param>
        /// <param name="manufacturingDate">Fecha de fabricación del vehículo.</param>
        public VehicleEntity(
            VehicleId id,
            LicensePlate licensePlate,
            string brand,
            string model,
            ManufacturingDate manufacturingDate)
            : base(
                id,
                licensePlate,
                brand,
                model,
                manufacturingDate)
        {
        }
    }
}
