using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Representa el identificador único de un vehículo.
    /// </summary>
    public readonly struct VehicleId : IEquatable<VehicleId>
    {
        private readonly Guid value;

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleId"/> struct.
        /// </summary>
        /// <param name="value">Identificador del vehículo.</param>
        public VehicleId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new DomainException("El identificador del vehículo no puede estar vacío.");
            }

            this.value = value;
        }

        /// <summary>
        /// Determina si dos identificadores de vehículo son iguales.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si ambos identificadores son iguales; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator ==(VehicleId left, VehicleId right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determina si dos identificadores de vehículo son diferentes.
        /// </summary>
        /// <param name="left">Primer identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns>
        /// <see langword="true"/> si ambos identificadores son diferentes; en caso contrario,
        /// <see langword="false"/>.
        /// </returns>
        public static bool operator !=(VehicleId left, VehicleId right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Obtiene el identificador como <see cref="Guid"/>.
        /// </summary>
        /// <returns>Identificador del vehículo.</returns>
        public Guid ToGuid()
        {
            return value;
        }

        /// <inheritdoc />
        public bool Equals(VehicleId other)
        {
            return value.Equals(other.value);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is VehicleId other && Equals(other);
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
