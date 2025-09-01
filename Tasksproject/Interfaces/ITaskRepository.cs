using Tasksproject.Models;
using TaskStatus = Tasksproject.Models.TaskStatus;

namespace Tasksproject.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem?> GetByIdIncludeDeletedAsync(int id);
        Task<(IEnumerable<TaskItem> tasks, int totalCount)> GetPagedAsync(
            int page, 
            int pageSize, 
            TaskStatus? status = null, 
            string? searchTerm = null);
        Task<TaskItem> AddAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task<bool> DeleteAsync(int id);
        Task<bool> RestoreAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}