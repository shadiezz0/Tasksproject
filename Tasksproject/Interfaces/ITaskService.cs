using Tasksproject.DTOs;

namespace Tasksproject.Interfaces
{
    public interface ITaskService
    {
        Task<PagedResult<TaskDto>> GetTasksAsync(TaskFilterDto filter);
        Task<TaskDto?> GetTaskByIdAsync(int id);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(int id);
        Task<TaskDto?> RestoreTaskAsync(int id);
    }
}