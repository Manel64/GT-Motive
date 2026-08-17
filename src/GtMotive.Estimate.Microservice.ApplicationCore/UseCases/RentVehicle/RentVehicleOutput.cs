using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Representa la salida del caso de uso de alquiler de vehículos.
    /// </summary>
    public sealed class RentVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleOutput"/> class.
        /// </summary>
        /// <param name="rental">Alquiler creado.</param>
        public RentVehicleOutput(Rental rental)
        {
            Rental = rental;
        }

        /// <summary>
        /// Gets el alquiler creado.
        /// </summary>
        public Rental Rental { get; }
    }
}
