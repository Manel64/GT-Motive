using System;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Representa el identificador de una persona que alquila un vehículo.
    /// </summary>
    public readonly struct PersonId : IEquatable<PersonId>
    {
        private readonly string value;

        /// <summary>
        /// Initializes a new instance of the <see cref="PersonId"/> struct.
        /// </summary>
        /// <param name="value">Identificador de la persona.</param>
        public PersonId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainException(
                    "El identificador de la persona no puede estar vacío.");
            }

            this.value = value.Trim();
        }

        /// <summary>
        /// Determina si dos identificadores de persona son iguales.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si los identificadores son iguales; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator ==(PersonId left, PersonId right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determina si dos identificadores de persona son diferentes.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si los identificadores son diferentes; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator !=(PersonId left, PersonId right)
        {
            return !(left == right);
        }

        /// <inheritdoc />
        public bool Equals(PersonId other)
        {
            return string.Equals(
                value,
                other.value,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is PersonId other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return StringComparer.OrdinalIgnoreCase.GetHashCode(value);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return value;
        }
    }
}
