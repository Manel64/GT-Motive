using System;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle
{
    /// <summary>
    /// Presentador del caso de uso para devolver vehículos.
    /// </summary>
    public sealed class ReturnVehiclePresenter :
        IWebApiPresenter,
        IReturnVehicleOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; } =
            new StatusCodeResult(StatusCodes.Status500InternalServerError);

        /// <inheritdoc />
        public void StandardHandle(ReturnVehicleOutput response)
        {
            ArgumentNullException.ThrowIfNull(response);

            var viewModel = new ReturnVehicleResponse(response.Rental);

            ActionResult = new OkObjectResult(viewModel);
        }

        /// <inheritdoc />
        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }
    }
}
