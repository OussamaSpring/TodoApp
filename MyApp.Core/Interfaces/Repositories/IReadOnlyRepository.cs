using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces.Repositories
{
    /// <summary>
    /// Defines read-only operations for a repository that manages entities.
    /// </summary>
    /// <typeparam name="T">The entity type managed by the repository.</typeparam>
    public interface IReadOnlyRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T> GetByIdAsync(int id);

    }
}
