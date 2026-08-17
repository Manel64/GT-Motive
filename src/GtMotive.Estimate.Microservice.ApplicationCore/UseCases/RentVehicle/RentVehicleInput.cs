using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Representa los datos necesarios para alquilar un vehículo.
    /// </summary>
    public sealed class RentVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleInput"/> class.
        /// </summary>
        /// <param name="vehicleId">Identificador del vehículo.</param>
        /// <param name="personId">Identificador de la persona.</param>
        public RentVehicleInput(
            VehicleId vehicleId,
            PersonId personId)
        {
            VehicleId = vehicleId;
            PersonId = personId;
        }

        /// <summary>
        /// Gets el identificador del vehículo.
        /// </summary>
        public VehicleId VehicleId { get; }

        /// <summary>
        /// Gets el identificador de la persona.
        /// </summary>
        public PersonId PersonId { get; }
    }
}
