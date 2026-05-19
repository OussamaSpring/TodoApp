using MyApp.Presentation.Views.Interfaces;
using MyApp.UseCases.TodoItems.DTOs;
using MyApp.UseCases.TodoItems.Interfaces;
using MyApp.Core.Entities;
using System;
using System.Threading.Tasks;

namespace TodoApp.Presentation.Presenters
{
    /// <summary>
    /// Handles UI behavior for the Todo module.
    /// </summary>
    public class TodoPresenter
    {
        private readonly ITodoView _view;

        private readonly ITodoService _service;

        public TodoPresenter(ITodoView view, ITodoService service)
        {
            _view = view;
            _service = service;

            _view.LoadTodos += OnLoadTodos;
            _view.TodoSelected += GetSelectedTodoItemById;
            _view.AddTodo += OnAddTodo;
            _view.UpdateTodo += OnUpdateTodo;
            _view.DeleteTodo += OnDeleteTodo;
        }

        private async void OnLoadTodos(object sender, EventArgs e)
        {
            await RefreshGridAsync();
        }

        private async void GetSelectedTodoItemById(object sender, int id)
        {
            if (id <= 0)
                return;
            var todo = await _service.GetByIdAsync(id);
            _view.FillInputFields(todo);
        }

        private async void OnAddTodo(object sender, EventArgs e)
        {
            var dto = new CreateTodoItemDto
            {
                Title = _view.TodoTitle,
                Description = _view.TodoDescription,
                Priority = _view.Priority,
                DueDate = _view.DueDate
            };

            await _service.CreateAsync(dto);

            _view.ShowMessage("Task added successfully.");

            await RefreshGridAsync();
        }

        private async void OnUpdateTodo(object sender, EventArgs e)
        {
            var dto = new UpdateTodoItemDto
            {
                Id = _view.TodoId,
                Title = _view.TodoTitle,
                Description = _view.TodoDescription,
                Priority = _view.Priority,
                IsCompleted = _view.IsCompleted,
                DueDate = _view.DueDate
            };

            await _service.UpdateAsync(dto);

            _view.ShowMessage("Task updated successfully.");

            await RefreshGridAsync();
        }

        private async void OnDeleteTodo(object sender, EventArgs e)
        {
            await _service.DeleteAsync(_view.TodoId);

            _view.ShowMessage("Task deleted successfully.");

            await RefreshGridAsync();
        }

        private async Task RefreshGridAsync()
        {
            var todos = await _service.GetAllAsync();

            _view.DisplayTodos(todos);
        }
    }
}