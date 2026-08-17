using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Representa la fecha de fabricación de un vehículo.
    /// </summary>
    public readonly struct ManufacturingDate
    {
        private const int MaximumVehicleAgeInYears = 5;

        private readonly DateOnly value;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManufacturingDate"/> struct.
        /// </summary>
        /// <param name="value">Fecha de fabricación del vehículo.</param>
        public ManufacturingDate(DateOnly value)
        {
            this.value = value;
        }

        /// <summary>
        /// Comprueba que la fecha de fabricación sea válida para formar parte de la flota.
        /// </summary>
        /// <param name="currentDate">Fecha actual utilizada para realizar la validación.</param>
        public void EnsureEligibleForFleet(DateOnly currentDate)
        {
            if (value > currentDate)
            {
                throw new DomainException(
                    "La fecha de fabricación no puede ser futura.");
            }

            if (value < currentDate.AddYears(-MaximumVehicleAgeInYears))
            {
                throw new DomainException(
                    "No se pueden añadir a la flota vehículos con más de 5 años.");
            }
        }

        /// <summary>
        /// Obtiene la fecha de fabricación.
        /// </summary>
        /// <returns>Fecha de fabricación del vehículo.</returns>
        public DateOnly ToDateOnly()
        {
            return value;
        }
    }
}
