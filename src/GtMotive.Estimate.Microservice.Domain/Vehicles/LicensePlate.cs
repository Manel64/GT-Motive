using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Representa la matrícula de un vehículo.
    /// </summary>
    public readonly struct LicensePlate : IEquatable<LicensePlate>
    {
        private readonly string value;

        /// <summary>
        /// Initializes a new instance of the <see cref="LicensePlate"/> struct.
        /// </summary>
        /// <param name="value">Matrícula del vehículo.</param>
        public LicensePlate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainException("La matrícula del vehículo no puede estar vacía.");
            }

            this.value = value.Trim();
        }

        /// <summary>
        /// Determina si dos matrículas son iguales.
        /// </summary>
        /// <param name="left">Primera matrícula.</param>
        /// <param name="right">Segunda matrícula.</param>
        /// <returns>
        /// <see langword="true"/> si ambas matrículas son iguales; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator ==(LicensePlate left, LicensePlate right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determina si dos matrículas son diferentes.
        /// </summary>
        /// <param name="left">Primera matrícula.</param>
        /// <param name="right">Segunda matrícula.</param>
        /// <returns>
        /// <see langword="true"/> si ambas matrículas son diferentes; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator !=(LicensePlate left, LicensePlate right)
        {
            return !(left == right);
        }

        /// <inheritdoc />
        public bool Equals(LicensePlate other)
        {
            return string.Equals(
                value,
                other.value,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is LicensePlate other && Equals(other);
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
