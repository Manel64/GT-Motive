using System;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Define la factoría encargada de crear alquileres.
    /// </summary>
    public interface IRentalFactory
    {
        /// <summary>
        /// Crea un nuevo alquiler.
        /// </summary>
        /// <param name="vehicleId">Identificador del vehículo.</param>
        /// <param name="personId">Identificador de la persona.</param>
        /// <param name="rentedAt">Fecha y hora de inicio del alquiler.</param>
        /// <returns>Nuevo alquiler.</returns>
        Rental NewRental(
            VehicleId vehicleId,
            PersonId personId,
            DateTimeOffset rentedAt);
    }
}
