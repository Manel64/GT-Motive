using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Gestiona las peticiones de creación de vehículos.
    /// </summary>
    public sealed class CreateVehicleRequestHandler :
        IRequestHandler<CreateVehicleRequest, IWebApiPresenter>
    {
        private readonly ICreateVehicleUseCase _useCase;
        private readonly CreateVehiclePresenter _presenter;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleRequestHandler"/> class.
        /// </summary>
        /// <param name="useCase">Caso de uso de creación de vehículos.</param>
        /// <param name="presenter">Presentador del caso de uso.</param>
        public CreateVehicleRequestHandler(
            ICreateVehicleUseCase useCase,
            CreateVehiclePresenter presenter)
        {
            _useCase = useCase;
            _presenter = presenter;
        }

        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            CreateVehicleRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var manufacturingDate = new ManufacturingDate(
                DateOnly.FromDateTime(request.ManufacturingDate));

            var input = new CreateVehicleInput(
                new LicensePlate(request.LicensePlate),
                request.Brand,
                request.Model,
                manufacturingDate);

            await _useCase.Execute(input);

            return _presenter;
        }
    }
}
