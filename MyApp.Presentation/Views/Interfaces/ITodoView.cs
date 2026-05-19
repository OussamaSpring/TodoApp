using MyApp.Core.Enums;
using MyApp.UseCases.TodoItems.DTOs;
using System;
using System.Collections.Generic;

namespace MyApp.Presentation.Views.Interfaces
{
    public interface ITodoView
    {
        event EventHandler LoadTodos;

        event EventHandler<int> TodoSelected;

        event EventHandler AddTodo;

        event EventHandler UpdateTodo;

        event EventHandler DeleteTodo;

        int TodoId { get; }

        string TodoTitle { get; }

        string TodoDescription { get; }

        PriorityLevel Priority { get; }

        bool IsCompleted { get; }

        DateTime? DueDate { get; }

        void DisplayTodos(IEnumerable<TodoItemDto> todos);

        void FillInputFields(UpdateTodoItemDto todo);

        void ShowMessage(string message);
    }
}