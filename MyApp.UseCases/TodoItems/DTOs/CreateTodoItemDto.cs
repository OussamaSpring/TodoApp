using MyApp.Core.Enums;
using System;

namespace MyApp.UseCases.TodoItems.DTOs
{
    /// <summary>
    /// DTO used for task creation.
    /// </summary>
    public class CreateTodoItemDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public PriorityLevel Priority { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
