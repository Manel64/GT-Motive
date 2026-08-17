using System;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Representa un vehículo disponible.
    /// </summary>
    public sealed class GetAvailableVehiclesResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GetAvailableVehiclesResponse"/> class.
        /// </summary>
        /// <param name="vehicle">Vehículo disponible.</param>
        public GetAvailableVehiclesResponse(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            Id = vehicle.Id.ToGuid();
            LicensePlate = vehicle.LicensePlate.ToString();
            Brand = vehicle.Brand;
            Model = vehicle.Model;
            ManufacturingDate = vehicle.ManufacturingDate
                .ToDateOnly()
                .ToDateTime(TimeOnly.MinValue);
        }

        /// <summary>
        /// Gets el identificador del vehículo.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets la matrícula del vehículo.
        /// </summary>
        public string LicensePlate { get; }

        /// <summary>
        /// Gets la marca del vehículo.
        /// </summary>
        public string Brand { get; }

        /// <summary>
        /// Gets el modelo del vehículo.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Gets la fecha de fabricación.
        /// </summary>
        public DateTime ManufacturingDate { get; }
    }
}
