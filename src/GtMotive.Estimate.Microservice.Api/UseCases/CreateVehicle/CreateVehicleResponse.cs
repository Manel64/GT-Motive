using System;
using System.ComponentModel.DataAnnotations;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Representa la respuesta de creación de un vehículo.
    /// </summary>
    public sealed class CreateVehicleResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleResponse"/> class.
        /// </summary>
        /// <param name="vehicle">Vehículo creado.</param>
        public CreateVehicleResponse(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            Id = vehicle.Id.ToGuid();
            LicensePlate = vehicle.LicensePlate.ToString();
            Brand = vehicle.Brand;
            Model = vehicle.Model;
            ManufacturingDate = vehicle.ManufacturingDate
                .ToDateOnly()
                .ToDateTime(TimeOnly.MinValue);
            IsAvailable = vehicle.IsAvailable;
        }

        /// <summary>
        /// Gets el identificador del vehículo.
        /// </summary>
        [Required]
        public Guid Id { get; }

        /// <summary>
        /// Gets la matrícula del vehículo.
        /// </summary>
        [Required]
        public string LicensePlate { get; }

        /// <summary>
        /// Gets la marca del vehículo.
        /// </summary>
        [Required]
        public string Brand { get; }

        /// <summary>
        /// Gets el modelo del vehículo.
        /// </summary>
        [Required]
        public string Model { get; }

        /// <summary>
        /// Gets la fecha de fabricación del vehículo.
        /// </summary>
        [Required]
        public DateTime ManufacturingDate { get; }

        /// <summary>
        /// Gets a value indicating whether el vehículo está disponible.
        /// </summary>
        [Required]
        public bool IsAvailable { get; }
    }
}
