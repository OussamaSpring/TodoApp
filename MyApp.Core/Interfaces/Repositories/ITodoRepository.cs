using MyApp.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces.Repositories
{
    public interface ITodoRepository : IRepository<TodoItem>
    {
        Task<IEnumerable<TodoItem>> GetCompletedAsync();
    }
}
