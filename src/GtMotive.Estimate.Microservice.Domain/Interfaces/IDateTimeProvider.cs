using System;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Proporciona acceso a la fecha y hora actual.
    /// </summary>
    public interface IDateTimeProvider
    {
        /// <summary>
        /// Gets la fecha y hora actual en UTC.
        /// </summary>
        DateTimeOffset UtcNow { get; }
    }
}
