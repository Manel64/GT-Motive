using System;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Infrastructure.Entities
{
    /// <summary>
    /// Implementación concreta de un alquiler de vehículo.
    /// </summary>
    internal sealed class RentalEntity : Rental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentalEntity"/> class.
        /// </summary>
        /// <param name="id">Identificador del alquiler.</param>
        /// <param name="vehicleId">Identificador del vehículo.</param>
        /// <param name="personId">Identificador de la persona.</param>
        /// <param name="rentedAt">Fecha y hora de inicio del alquiler.</param>
        public RentalEntity(
            RentalId id,
            VehicleId vehicleId,
            PersonId personId,
            DateTimeOffset rentedAt)
            : base(
                id,
                vehicleId,
                personId,
                rentedAt)
        {
        }
    }
}
