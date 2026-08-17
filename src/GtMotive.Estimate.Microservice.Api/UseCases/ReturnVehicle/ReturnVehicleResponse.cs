using System;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle
{
    /// <summary>
    /// Representa la respuesta de la devolución de un vehículo.
    /// </summary>
    public sealed class ReturnVehicleResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleResponse"/> class.
        /// </summary>
        /// <param name="rental">Alquiler finalizado.</param>
        public ReturnVehicleResponse(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            RentalId = rental.Id.ToGuid();
            VehicleId = rental.VehicleId.ToGuid();
            PersonId = rental.PersonId.ToString();
            RentedAt = rental.RentedAt;
            ReturnedAt = rental.ReturnedAt;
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
        /// Gets la fecha y hora de devolución.
        /// </summary>
        public DateTimeOffset? ReturnedAt { get; }

        /// <summary>
        /// Gets a value indicating whether el alquiler continúa activo.
        /// </summary>
        public bool IsActive { get; }
    }
}
