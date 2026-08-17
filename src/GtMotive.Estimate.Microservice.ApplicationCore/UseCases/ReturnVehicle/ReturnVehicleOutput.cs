using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Representa la salida del caso de uso de devolución de vehículos.
    /// </summary>
    public sealed class ReturnVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleOutput"/> class.
        /// </summary>
        /// <param name="rental">Alquiler finalizado.</param>
        public ReturnVehicleOutput(Rental rental)
        {
            Rental = rental;
        }

        /// <summary>
        /// Gets el alquiler finalizado.
        /// </summary>
        public Rental Rental { get; }
    }
}
