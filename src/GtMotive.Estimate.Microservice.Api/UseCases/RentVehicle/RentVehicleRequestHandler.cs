using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Gestiona las peticiones para alquilar vehículos.
    /// </summary>
    public sealed class RentVehicleRequestHandler :
        IRequestHandler<RentVehicleRequest, IWebApiPresenter>
    {
        private readonly IRentVehicleUseCase _useCase;
        private readonly RentVehiclePresenter _presenter;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleRequestHandler"/> class.
        /// </summary>
        /// <param name="useCase">Caso de uso para alquilar vehículos.</param>
        /// <param name="presenter">Presentador del caso de uso.</param>
        public RentVehicleRequestHandler(
            IRentVehicleUseCase useCase,
            RentVehiclePresenter presenter)
        {
            _useCase = useCase;
            _presenter = presenter;
        }

        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            RentVehicleRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var input = new RentVehicleInput(
                new VehicleId(request.VehicleId),
                new PersonId(request.PersonId));

            await _useCase.Execute(input);

            return _presenter;
        }
    }
}
