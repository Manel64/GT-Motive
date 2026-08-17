using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle
{
    /// <summary>
    /// Gestiona las peticiones para devolver vehículos alquilados.
    /// </summary>
    public sealed class ReturnVehicleRequestHandler :
        IRequestHandler<ReturnVehicleRequest, IWebApiPresenter>
    {
        private readonly IReturnVehicleUseCase useCase;
        private readonly ReturnVehiclePresenter presenter;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleRequestHandler"/> class.
        /// </summary>
        /// <param name="useCase">Caso de uso para devolver vehículos.</param>
        /// <param name="presenter">Presentador del caso de uso.</param>
        public ReturnVehicleRequestHandler(
            IReturnVehicleUseCase useCase,
            ReturnVehiclePresenter presenter)
        {
            this.useCase = useCase;
            this.presenter = presenter;
        }

        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            ReturnVehicleRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var input = new ReturnVehicleInput(
                new RentalId(request.RentalId));

            await useCase.Execute(input);

            return presenter;
        }
    }
}
