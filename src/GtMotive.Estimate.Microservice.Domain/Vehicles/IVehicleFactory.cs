namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Define la factoría encargada de crear vehículos.
    /// </summary>
    public interface IVehicleFactory
    {
        /// <summary>
        /// Crea un nuevo vehículo.
        /// </summary>
        /// <param name="licensePlate">Matrícula del vehículo.</param>
        /// <param name="brand">Marca del vehículo.</param>
        /// <param name="model">Modelo del vehículo.</param>
        /// <param name="manufacturingDate">Fecha de fabricación.</param>
        /// <returns>Nuevo vehículo.</returns>
        Vehicle NewVehicle(
            LicensePlate licensePlate,
            string brand,
            string model,
            ManufacturingDate manufacturingDate);
    }
}
