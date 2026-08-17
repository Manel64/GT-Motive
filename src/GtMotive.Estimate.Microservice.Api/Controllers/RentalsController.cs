using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Gestiona las operaciones relacionadas con los alquileres.
    /// </summary>
    [ApiController]
    [Route("api/rentals")]
    public sealed class RentalsController : ControllerBase
    {
        private readonly IMediator mediator;
        private readonly IAppLogger<RentalsController> appLogger;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentalsController"/> class.
        /// </summary>
        /// <param name="mediator">Mediador de peticiones.</param>
        /// <param name="appLogger">Logger de la aplicación.</param>
        public RentalsController(
            IMediator mediator,
            IAppLogger<RentalsController> appLogger)
        {
            this.mediator = mediator;
            this.appLogger = appLogger;
        }

        /// <summary>
        /// Alquila un vehículo a una persona.
        /// </summary>
        /// <param name="request">Datos del alquiler.</param>
        /// <returns>Alquiler creado.</returns>
        [HttpPost]
        [ProducesResponseType(
            typeof(RentVehicleResponse),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post(
            [FromBody, Required] RentVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            appLogger.LogDebug(
                "Solicitud para alquilar un vehículo. Request: {@request}",
                request);

            var presenter = await mediator.Send(request);

            return presenter.ActionResult;
        }

        /// <summary>
        /// Devuelve un vehículo alquilado.
        /// </summary>
        /// <param name="rentalId">Identificador del alquiler.</param>
        /// <returns>Alquiler finalizado.</returns>
        [HttpPost("{rentalId:guid}/return")]
        [ProducesResponseType(
            typeof(ReturnVehicleResponse),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Return(Guid rentalId)
        {
            var request = new ReturnVehicleRequest
            {
                RentalId = rentalId,
            };

            appLogger.LogDebug(
                "Solicitud para devolver el alquiler {RentalId}.",
                rentalId);

            var presenter = await mediator.Send(request);

            return presenter.ActionResult;
        }
    }
}
