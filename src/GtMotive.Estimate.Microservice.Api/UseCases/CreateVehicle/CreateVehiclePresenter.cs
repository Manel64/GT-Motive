using System;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Presentador del caso de uso de creación de vehículos.
    /// </summary>
    public sealed class CreateVehiclePresenter :
        IWebApiPresenter,
        ICreateVehicleOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; } =
            new StatusCodeResult(StatusCodes.Status500InternalServerError);

        /// <inheritdoc />
        public void StandardHandle(CreateVehicleOutput response)
        {
            ArgumentNullException.ThrowIfNull(response);

            var viewModel = new CreateVehicleResponse(response.Vehicle);

            ActionResult = new ObjectResult(viewModel)
            {
                StatusCode = StatusCodes.Status201Created,
            };
        }
    }
}
