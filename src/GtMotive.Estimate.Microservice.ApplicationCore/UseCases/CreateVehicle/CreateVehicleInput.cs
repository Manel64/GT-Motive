using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Representa los datos de entrada necesarios para crear un vehículo.
    /// </summary>
    public sealed class CreateVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleInput"/> class.
        /// </summary>
        /// <param name="licensePlate">Matrícula del vehículo.</param>
        /// <param name="brand">Marca del vehículo.</param>
        /// <param name="model">Modelo del vehículo.</param>
        /// <param name="manufacturingDate">Fecha de fabricación.</param>
        public CreateVehicleInput(
            LicensePlate licensePlate,
            string brand,
            string model,
            ManufacturingDate manufacturingDate)
        {
            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
            ManufacturingDate = manufacturingDate;
        }

        /// <summary>
        /// Gets la matrícula del vehículo.
        /// </summary>
        public LicensePlate LicensePlate { get; }

        /// <summary>
        /// Gets la marca del vehículo.
        /// </summary>
        public string Brand { get; }

        /// <summary>
        /// Gets el modelo del vehículo.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Gets la fecha de fabricación.
        /// </summary>
        public ManufacturingDate ManufacturingDate { get; }
    }
}
