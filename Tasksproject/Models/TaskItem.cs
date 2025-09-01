using System.ComponentModel.DataAnnotations;

namespace Tasksproject.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        //data annotations
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        
        public TaskStatus Status { get; set; } = TaskStatus.New;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; } = false;
    }
    
    public enum TaskPriority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }
    
    public enum TaskStatus
    {
        New = 1,
        InProgress = 2,
        Completed = 3,
        Archived = 4
    }
}