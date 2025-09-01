using Tasksproject.DTOs;
using Tasksproject.Domain.Interfaces;
using Tasksproject.Interfaces;
using Tasksproject.Models;

namespace Tasksproject.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ILogger<TaskService> _logger;

        public TaskService(ITaskRepository taskRepository, ILogger<TaskService> logger)
        {
            _taskRepository = taskRepository;
            _logger = logger;
        }

        public async Task<PagedResult<TaskDto>> GetTasksAsync(TaskFilterDto filter)
        {
            try
            {
                var (tasks, totalCount) = await _taskRepository.GetPagedAsync(
                    filter.Page, 
                    filter.PageSize, 
                    filter.Status, 
                    filter.SearchTerm);

                var taskDtos = tasks.Select(t => MapToDto(t)).ToList();

                return new PagedResult<TaskDto>
                {
                    Items = taskDtos,
                    TotalCount = totalCount,
                    Page = filter.Page,
                    PageSize = filter.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tasks with filter {@Filter}", filter);
                throw;
            }
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            try
            {
                var task = await _taskRepository.GetByIdAsync(id);
                return task != null ? MapToDto(task) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving task with ID {TaskId}", id);
                throw;
            }
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            try
            {
                var task = new TaskItem
                {
                    Title = createTaskDto.Title,
                    Description = createTaskDto.Description,
                    DueDate = createTaskDto.DueDate,
                    Priority = createTaskDto.Priority,
                    Status = TaskStatus.New
                };

                var createdTask = await _taskRepository.AddAsync(task);
                return MapToDto(createdTask);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task {@CreateTaskDto}", createTaskDto);
                throw;
            }
        }

        public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            try
            {
                var existingTask = await _taskRepository.GetByIdAsync(id);
                if (existingTask == null)
                    return null;

                // Update only provided fields
                if (!string.IsNullOrWhiteSpace(updateTaskDto.Title))
                    existingTask.Title = updateTaskDto.Title;

                if (updateTaskDto.Description != null)
                    existingTask.Description = updateTaskDto.Description;

                if (updateTaskDto.DueDate.HasValue)
                    existingTask.DueDate = updateTaskDto.DueDate;

                if (updateTaskDto.Priority.HasValue)
                    existingTask.Priority = updateTaskDto.Priority.Value;

                if (updateTaskDto.Status.HasValue)
                    existingTask.Status = updateTaskDto.Status.Value;

                var updatedTask = await _taskRepository.UpdateAsync(existingTask);
                return MapToDto(updatedTask);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task with ID {TaskId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            try
            {
                return await _taskRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task with ID {TaskId}", id);
                throw;
            }
        }

        public async Task<TaskDto?> RestoreTaskAsync(int id)
        {
            try
            {
                var restored = await _taskRepository.RestoreAsync(id);
                if (!restored)
                    return null;

                var task = await _taskRepository.GetByIdAsync(id);
                return task != null ? MapToDto(task) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring task with ID {TaskId}", id);
                throw;
            }
        }

        private static TaskDto MapToDto(TaskItem task)
        {
            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}