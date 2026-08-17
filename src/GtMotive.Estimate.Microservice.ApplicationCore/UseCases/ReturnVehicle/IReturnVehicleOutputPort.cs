namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Define el puerto de salida del caso de uso de devolución de vehículos.
    /// </summary>
    public interface IReturnVehicleOutputPort :
        IOutputPortStandard<ReturnVehicleOutput>,
        IOutputPortNotFound
    {
    }
}
