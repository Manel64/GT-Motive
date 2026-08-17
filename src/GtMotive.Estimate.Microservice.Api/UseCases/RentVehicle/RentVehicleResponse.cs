using System;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Representa la respuesta de un alquiler de vehículo.
    /// </summary>
    public sealed class RentVehicleResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleResponse"/> class.
        /// </summary>
        /// <param name="rental">Alquiler creado.</param>
        public RentVehicleResponse(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            RentalId = rental.Id.ToGuid();
            VehicleId = rental.VehicleId.ToGuid();
            PersonId = rental.PersonId.ToString();
            RentedAt = rental.RentedAt;
            IsActive = rental.IsActive;
        }

        /// <summary>
        /// Gets el identificador del alquiler.
        /// </summary>
        public Guid RentalId { get; }

        /// <summary>
        /// Gets el identificador del vehículo.
        /// </summary>
        public Guid VehicleId { get; }

        /// <summary>
        /// Gets el identificador de la persona.
        /// </summary>
        public string PersonId { get; }

        /// <summary>
        /// Gets la fecha y hora de inicio del alquiler.
        /// </summary>
        public DateTimeOffset RentedAt { get; }

        /// <summary>
        /// Gets a value indicating whether el alquiler está activo.
        /// </summary>
        public bool IsActive { get; }
    }
}
