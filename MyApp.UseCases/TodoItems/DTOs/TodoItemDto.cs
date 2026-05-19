using MyApp.Core.Enums;
using System;

namespace MyApp.UseCases.TodoItems.DTOs
{
    /// <summary>
    /// DTO used to display task information.
    /// </summary>
    public class TodoItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public PriorityLevel Priority { get; set; }

        public bool IsCompleted { get; set; }

    }
}