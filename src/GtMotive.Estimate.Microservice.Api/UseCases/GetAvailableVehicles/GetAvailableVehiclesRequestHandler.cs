using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Gestiona las peticiones para obtener los vehículos disponibles.
    /// </summary>
    public sealed class GetAvailableVehiclesRequestHandler :
        IRequestHandler<GetAvailableVehiclesRequest, IWebApiPresenter>
    {
        private readonly IGetAvailableVehiclesUseCase useCase;
        private readonly GetAvailableVehiclesPresenter presenter;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAvailableVehiclesRequestHandler"/> class.
        /// </summary>
        /// <param name="useCase">Caso de uso.</param>
        /// <param name="presenter">Presentador.</param>
        public GetAvailableVehiclesRequestHandler(
            IGetAvailableVehiclesUseCase useCase,
            GetAvailableVehiclesPresenter presenter)
        {
            this.useCase = useCase;
            this.presenter = presenter;
        }

        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            GetAvailableVehiclesRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var input = new GetAvailableVehiclesInput();

            await useCase.Execute(input);

            return presenter;
        }
    }
}
