using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.DataBase;
using TaskManagement.Infrastructure.Interface;

namespace TaskManagement.Infrastructure.Repository
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.TaskItems.ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.TaskItems.FindAsync(id);
        }

        public async Task<TaskItem> CreateAsync(TaskItem taskItem)
        {
            await _context.TaskItems.AddAsync(taskItem);
            await _context.SaveChangesAsync();
            return taskItem;
        }

        public async Task<TaskItem?> UpdateAsync(TaskItem taskItem)
        {
            var existing = await _context.TaskItems.FindAsync(taskItem.TaskItemId);
            if (existing == null) return null;

            existing.Title = taskItem.Title;
            existing.IsCompleted = taskItem.IsCompleted;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.TaskItems.FindAsync(id);
            if (existing == null) return false;

            _context.TaskItems.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
