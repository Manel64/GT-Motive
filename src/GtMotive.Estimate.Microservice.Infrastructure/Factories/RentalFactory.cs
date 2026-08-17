using System;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.Entities;

namespace GtMotive.Estimate.Microservice.Infrastructure.Factories
{
    /// <summary>
    /// Factoría encargada de crear alquileres.
    /// </summary>
    public sealed class RentalFactory : IRentalFactory
    {
        /// <inheritdoc />
        public Rental NewRental(
            VehicleId vehicleId,
            PersonId personId,
            DateTimeOffset rentedAt)
        {
            return new RentalEntity(
                new RentalId(Guid.NewGuid()),
                vehicleId,
                personId,
                rentedAt);
        }
    }
}
