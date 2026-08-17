using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence.InMemory
{
    /// <summary>
    /// Implementación en memoria de la unidad de trabajo.
    /// </summary>
    public sealed class InMemoryUnitOfWork : IUnitOfWork
    {
        /// <inheritdoc />
        public Task<int> Save()
        {
            return Task.FromResult(0);
        }
    }
}
