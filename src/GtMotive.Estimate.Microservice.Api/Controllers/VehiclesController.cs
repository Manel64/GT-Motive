using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Gestiona las operaciones relacionadas con los vehículos.
    /// </summary>
    [ApiController]
    [Route("api/vehicles")]
    public sealed class VehiclesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAppLogger<VehiclesController> _appLogger;

        /// <summary>
        /// Initializes a new instance of the <see cref="VehiclesController"/> class.
        /// </summary>
        /// <param name="mediator">Mediador de peticiones.</param>
        /// <param name="appLogger">Logger de la aplicación.</param>
        public VehiclesController(
            IMediator mediator,
            IAppLogger<VehiclesController> appLogger)
        {
            _mediator = mediator;
            _appLogger = appLogger;
        }

        /// <summary>
        /// Crea un nuevo vehículo en la flota.
        /// </summary>
        /// <param name="request">Datos del vehículo.</param>
        /// <returns>Vehículo creado.</returns>
        [HttpPost]
        [ProducesResponseType(
            typeof(CreateVehicleResponse),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post(
            [FromBody, Required] CreateVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            _appLogger.LogDebug(
                "Solicitud para crear vehículo. Request: {@request}",
                request);

            var presenter = await _mediator.Send(request);

            return presenter.ActionResult;
        }

        /// <summary>
        /// Obtiene los vehículos disponibles para alquiler.
        /// </summary>
        /// <returns>Lista de vehículos disponibles.</returns>
        [HttpGet("available")]
        [ProducesResponseType(
            typeof(GetAvailableVehiclesResponse[]),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailable()
        {
            _appLogger.LogDebug(
                "Solicitud para obtener los vehículos disponibles.");

            var request = new GetAvailableVehiclesRequest();

            var presenter = await _mediator.Send(request);

            return presenter.ActionResult;
        }
    }
}
