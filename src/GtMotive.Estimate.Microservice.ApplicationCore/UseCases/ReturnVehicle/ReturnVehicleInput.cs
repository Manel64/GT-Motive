using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Representa los datos necesarios para devolver un vehículo.
    /// </summary>
    public sealed class ReturnVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleInput"/> class.
        /// </summary>
        /// <param name="rentalId">Identificador del alquiler.</param>
        public ReturnVehicleInput(RentalId rentalId)
        {
            RentalId = rentalId;
        }

        /// <summary>
        /// Gets el identificador del alquiler.
        /// </summary>
        public RentalId RentalId { get; }
    }
}
