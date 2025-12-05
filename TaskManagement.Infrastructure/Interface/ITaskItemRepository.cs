using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Interface
{
    public interface ITaskItemRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskItem taskItem);
        Task<TaskItem?> UpdateAsync(TaskItem taskItem);
        Task<bool> DeleteAsync(int id);
    }
}
