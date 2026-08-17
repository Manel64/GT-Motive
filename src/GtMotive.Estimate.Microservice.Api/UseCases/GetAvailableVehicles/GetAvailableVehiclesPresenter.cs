using System;
using System.Linq;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Presentador del caso de uso para obtener vehículos disponibles.
    /// </summary>
    public sealed class GetAvailableVehiclesPresenter :
        IWebApiPresenter,
        IGetAvailableVehiclesOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; } =
            new StatusCodeResult(500);

        /// <inheritdoc />
        public void StandardHandle(GetAvailableVehiclesOutput response)
        {
            ArgumentNullException.ThrowIfNull(response);

            var viewModel = response.Vehicles
                .Select(vehicle => new GetAvailableVehiclesResponse(vehicle))
                .ToArray();

            ActionResult = new OkObjectResult(viewModel);
        }
    }
}
