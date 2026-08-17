using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence.InMemory
{
    /// <summary>
    /// Implementación en memoria del repositorio de alquileres.
    /// </summary>
    public sealed class InMemoryRentalRepository : IRentalRepository
    {
        private readonly ConcurrentDictionary<RentalId, Rental> rentals = new();

        /// <inheritdoc />
        public Task Add(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            return !rentals.TryAdd(rental.Id, rental)
                ? throw new InvalidOperationException(
                    "Ya existe un alquiler con el mismo identificador.")
                : Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task<Rental> GetBy(RentalId rentalId)
        {
            rentals.TryGetValue(rentalId, out var rental);

            return Task.FromResult(rental);
        }

        /// <inheritdoc />
        public Task<bool> HasActiveRental(PersonId personId)
        {
            var hasActiveRental = rentals.Values.Any(
                rental => rental.PersonId == personId && rental.IsActive);

            return Task.FromResult(hasActiveRental);
        }

        /// <inheritdoc />
        public Task Update(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            if (!rentals.ContainsKey(rental.Id))
            {
                throw new InvalidOperationException(
                    "No se puede actualizar un alquiler que no existe.");
            }

            rentals[rental.Id] = rental;

            return Task.CompletedTask;
        }
    }
}
