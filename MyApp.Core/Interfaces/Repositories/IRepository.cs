
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces.Repositories
{
    /// <summary>
    /// Defines write and read operations for a repository that manages entities.
    /// </summary>
    /// <typeparam name="T">The entity type managed by the repository.</typeparam>
    public interface IRepository<T> : IReadOnlyRepository<T> where T : class
    {
        Task AddAsync(T entity);

        Task UpdateAsync(T entity);

        Task DeleteAsync(int id);
    }
}
