namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Define el puerto de salida del caso de uso de alquiler de vehículos.
    /// </summary>
    public interface IRentVehicleOutputPort :
        IOutputPortStandard<RentVehicleOutput>,
        IOutputPortNotFound
    {
    }
}
