namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Representa un vehículo de la flota de renting.
    /// </summary>
    public abstract class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        protected Vehicle()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        /// <param name="id">Identificador del vehículo.</param>
        /// <param name="licensePlate">Matrícula del vehículo.</param>
        /// <param name="brand">Marca del vehículo.</param>
        /// <param name="model">Modelo del vehículo.</param>
        /// <param name="manufacturingDate">Fecha de fabricación del vehículo.</param>
        protected Vehicle(
            VehicleId id,
            LicensePlate licensePlate,
            string brand,
            string model,
            ManufacturingDate manufacturingDate)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new DomainException(
                    "La marca del vehículo no puede estar vacía.");
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new DomainException(
                    "El modelo del vehículo no puede estar vacío.");
            }

            Id = id;
            LicensePlate = licensePlate;
            Brand = brand.Trim();
            Model = model.Trim();
            ManufacturingDate = manufacturingDate;
            IsAvailable = true;
        }

        /// <summary>
        /// Gets or sets el identificador del vehículo.
        /// </summary>
        public VehicleId Id { get; protected set; }

        /// <summary>
        /// Gets or sets la matrícula del vehículo.
        /// </summary>
        public LicensePlate LicensePlate { get; protected set; }

        /// <summary>
        /// Gets or sets la marca del vehículo.
        /// </summary>
        public string Brand { get; protected set; }

        /// <summary>
        /// Gets or sets el modelo del vehículo.
        /// </summary>
        public string Model { get; protected set; }

        /// <summary>
        /// Gets or sets la fecha de fabricación del vehículo.
        /// </summary>
        public ManufacturingDate ManufacturingDate { get; protected set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets el vehículo está disponible para ser alquilado.
        /// </summary>
        public bool IsAvailable { get; protected set; }

        /// <summary>
        /// Marca el vehículo como alquilado.
        /// </summary>
        public void Rent()
        {
            if (!IsAvailable)
            {
                throw new DomainException(
                    "El vehículo no está disponible para ser alquilado.");
            }

            IsAvailable = false;
        }

        /// <summary>
        /// Marca el vehículo como disponible después de su devolución.
        /// </summary>
        public void Return()
        {
            if (IsAvailable)
            {
                throw new DomainException(
                    "El vehículo ya se encuentra disponible.");
            }

            IsAvailable = true;
        }
    }
}
