using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Define las operaciones de persistencia de alquileres.
    /// </summary>
    public interface IRentalRepository
    {
        /// <summary>
        /// Añade un nuevo alquiler.
        /// </summary>
        /// <param name="rental">Alquiler que se va a añadir.</param>
        /// <returns>Tarea que representa la operación asíncrona.</returns>
        Task Add(Rental rental);

        /// <summary>
        /// Obtiene un alquiler por su identificador.
        /// </summary>
        /// <param name="rentalId">Identificador del alquiler.</param>
        /// <returns>Alquiler encontrado.</returns>
        Task<Rental> GetBy(RentalId rentalId);

        /// <summary>
        /// Comprueba si una persona tiene actualmente un alquiler activo.
        /// </summary>
        /// <param name="personId">Identificador de la persona.</param>
        /// <returns>
        /// <see langword="true"/> si la persona tiene un alquiler activo;
        /// en caso contrario, <see langword="false"/>.
        /// </returns>
        Task<bool> HasActiveRental(PersonId personId);

        /// <summary>
        /// Actualiza un alquiler.
        /// </summary>
        /// <param name="rental">Alquiler que se va a actualizar.</param>
        /// <returns>Tarea que representa la operación asíncrona.</returns>
        Task Update(Rental rental);
    }
}
