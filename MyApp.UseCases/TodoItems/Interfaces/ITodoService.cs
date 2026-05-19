using MyApp.UseCases.TodoItems.DTOs;
using MyApp.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.UseCases.TodoItems.Interfaces
{
    public interface ITodoService
    {
        Task<UpdateTodoItemDto> GetByIdAsync(int id);
        Task<IEnumerable<TodoItemDto>> GetAllAsync();

        Task CreateAsync(CreateTodoItemDto dto);

        Task UpdateAsync(UpdateTodoItemDto dto);

        Task DeleteAsync(int id);
    }
}
