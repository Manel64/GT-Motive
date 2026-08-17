using System;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Representa la petición para alquilar un vehículo.
    /// </summary>
    public sealed class RentVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>
        /// Gets or sets el identificador del vehículo.
        /// </summary>
        [Required]
        public Guid VehicleId { get; set; }

        /// <summary>
        /// Gets or sets el identificador de la persona.
        /// </summary>
        [Required]
        public string PersonId { get; set; }
    }
}
