using System;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Representa el identificador único de un alquiler.
    /// </summary>
    public readonly struct RentalId : IEquatable<RentalId>
    {
        private readonly Guid value;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentalId"/> struct.
        /// </summary>
        /// <param name="value">Identificador del alquiler.</param>
        public RentalId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new DomainException(
                    "El identificador del alquiler no puede estar vacío.");
            }

            this.value = value;
        }

        /// <summary>
        /// Determina si dos identificadores de alquiler son iguales.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si ambos identificadores son iguales; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator ==(RentalId left, RentalId right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determina si dos identificadores de alquiler son diferentes.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si ambos identificadores son diferentes; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator !=(RentalId left, RentalId right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Obtiene el identificador como <see cref="Guid"/>.
        /// </summary>
        /// <returns>Identificador del alquiler.</returns>
        public Guid ToGuid()
        {
            return value;
        }

        /// <inheritdoc />
        public bool Equals(RentalId other)
        {
            return value.Equals(other.value);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is RentalId other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return value.ToString();
        }
    }
}
