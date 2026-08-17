using System;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Representa el alquiler de un vehículo por una persona.
    /// </summary>
    public abstract class Rental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rental"/> class.
        /// </summary>
        protected Rental()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Rental"/> class.
        /// </summary>
        /// <param name="id">Identificador del alquiler.</param>
        /// <param name="vehicleId">Identificador del vehículo.</param>
        /// <param name="personId">Identificador de la persona.</param>
        /// <param name="rentedAt">Fecha y hora de inicio del alquiler.</param>
        protected Rental(
            RentalId id,
            VehicleId vehicleId,
            PersonId personId,
            DateTimeOffset rentedAt)
        {
            Id = id;
            VehicleId = vehicleId;
            PersonId = personId;
            RentedAt = rentedAt;
        }

        /// <summary>
        /// Gets or sets el identificador del alquiler.
        /// </summary>
        public RentalId Id { get; protected set; }

        /// <summary>
        /// Gets or sets el identificador del vehículo alquilado.
        /// </summary>
        public VehicleId VehicleId { get; protected set; }

        /// <summary>
        /// Gets or sets el identificador de la persona que realiza el alquiler.
        /// </summary>
        public PersonId PersonId { get; protected set; }

        /// <summary>
        /// Gets or sets la fecha y hora de inicio del alquiler.
        /// </summary>
        public DateTimeOffset RentedAt { get; protected set; }

        /// <summary>
        /// Gets or sets la fecha y hora de devolución del vehículo.
        /// </summary>
        public DateTimeOffset? ReturnedAt { get; protected set; }

        /// <summary>
        /// Gets a value indicating whether el alquiler se encuentra activo.
        /// </summary>
        public bool IsActive => !ReturnedAt.HasValue;

        /// <summary>
        /// Finaliza el alquiler indicando la fecha y hora de devolución.
        /// </summary>
        /// <param name="returnedAt">Fecha y hora de devolución.</param>
        public void Return(DateTimeOffset returnedAt)
        {
            if (!IsActive)
            {
                throw new DomainException(
                    "El alquiler ya ha sido finalizado.");
            }

            if (returnedAt < RentedAt)
            {
                throw new DomainException(
                    "La fecha de devolución no puede ser anterior a la fecha de alquiler.");
            }

            ReturnedAt = returnedAt;
        }
    }
}
