using System;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Presentador del caso de uso para alquilar un vehículo.
    /// </summary>
    public sealed class RentVehiclePresenter :
        IWebApiPresenter,
        IRentVehicleOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; } =
            new StatusCodeResult(StatusCodes.Status500InternalServerError);

        /// <inheritdoc />
        public void StandardHandle(RentVehicleOutput response)
        {
            ArgumentNullException.ThrowIfNull(response);

            var viewModel = new RentVehicleResponse(response.Rental);

            ActionResult = new ObjectResult(viewModel)
            {
                StatusCode = StatusCodes.Status201Created,
            };
        }

        /// <inheritdoc />
        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }
    }
}
