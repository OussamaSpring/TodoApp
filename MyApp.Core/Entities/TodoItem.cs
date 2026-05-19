using MyApp.Core.Enums;
using System;

namespace MyApp.Core.Entities
{
    /// <summary>
    /// Represents a task item in the application.
    /// </summary>
    public class TodoItem : BaseEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsCompleted { get; set; }

        public PriorityLevel Priority { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
