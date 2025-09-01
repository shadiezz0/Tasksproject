using Microsoft.EntityFrameworkCore;
using Tasksproject.Data;
using Tasksproject.Domain.Interfaces;
using Tasksproject.Models;

namespace Tasksproject.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskItem?> GetByIdIncludeDeletedAsync(int id)
        {
            return await _context.Tasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<(IEnumerable<TaskItem> tasks, int totalCount)> GetPagedAsync(
            int page, 
            int pageSize, 
            TaskStatus? status = null, 
            string? searchTerm = null)
        {
            var query = _context.Tasks.AsQueryable();

            // Apply status filter
            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(t => t.Title.Contains(searchTerm) || 
                                       (t.Description != null && t.Description.Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (tasks, totalCount);
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            task.UpdatedAt = DateTime.UtcNow;
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await GetByIdIncludeDeletedAsync(id);
            if (task == null || task.IsDeleted)
                return false;

            task.IsDeleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreAsync(int id)
        {
            var task = await GetByIdIncludeDeletedAsync(id);
            if (task == null || !task.IsDeleted)
                return false;

            task.IsDeleted = false;
            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tasks.AnyAsync(t => t.Id == id);
        }
    }
}