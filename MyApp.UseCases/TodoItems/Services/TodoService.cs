using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces.Repositories;
using MyApp.UseCases.TodoItems.DTOs;
using MyApp.UseCases.TodoItems.Interfaces;

namespace MyApp.UseCases.TodoItems.Services
{
    /// <summary>
    /// Handles todo-related application workflows.
    /// </summary>
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateTodoItemDto> GetByIdAsync(int id)
        {
            var todo = await _repository.GetByIdAsync(id);
            if (todo == null)
                return null;
            
            return new UpdateTodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                Priority = todo.Priority,
                DueDate = todo.DueDate
            };
        }

        public async Task<IEnumerable<TodoItemDto>> GetAllAsync()
        {
            var todos = await _repository.GetAllAsync();

            return todos.Select(x => new TodoItemDto
            {
                Id = x.Id,
                Title = x.Title,
                IsCompleted = x.IsCompleted,
                Priority = x.Priority
            });
        }

        public async Task CreateAsync(CreateTodoItemDto dto)
        {
            var entity = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = (PriorityLevel)dto.Priority,
                DueDate = dto.DueDate,
                CreatedAt = DateTime.Now,
                IsCompleted = false
            };

            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(UpdateTodoItemDto dto)
        {
            var entity = new TodoItem
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                Priority = dto.Priority,
                DueDate = dto.DueDate
            };

            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}