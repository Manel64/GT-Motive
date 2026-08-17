using System;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle
{
    /// <summary>
    /// Representa la petición para devolver un vehículo alquilado.
    /// </summary>
    public sealed class ReturnVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>
        /// Gets or sets el identificador del alquiler.
        /// </summary>
        public Guid RentalId { get; set; }
    }
}
