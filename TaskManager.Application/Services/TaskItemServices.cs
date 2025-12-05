using TaskManagement.Application.Dto;
using TaskManagement.Application.Interface;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Interface;
using TaskManagement.Infrastructure.Repository;

namespace TaskManagement.Application.Services
{
    public class TaskItemServices : ITaskItemService
    {
        private readonly ITaskItemRepository _repo;

        public TaskItemServices(ITaskItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<TaskItemDto>> GetAllTaskItemsAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(t => new TaskItemDto
            {
                TaskItemId = t.TaskItemId,
                Title = t.Title,
                IsCompleted = t.IsCompleted
            });
        }

        public async Task<TaskItemDto?> GetTaskItemByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return null;

            return new TaskItemDto
            {
                TaskItemId = item.TaskItemId,
                Title = item.Title,
                IsCompleted = item.IsCompleted
            };
        }

        public async Task<TaskItemDto> CreateTaskItemAsync(TaskItemDto dto)
        {
            var entity = new TaskItem
            {
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };

            var created = await _repo.CreateAsync(entity);

            dto.TaskItemId = created.TaskItemId;
            return dto;
        }

        public async Task<TaskItemDto?> UpdateTaskItemAsync(int id, TaskItemDto dto)
        {
            var entity = new TaskItem
            {
                TaskItemId = id,
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return null;

            return new TaskItemDto
            {
                TaskItemId = updated.TaskItemId,
                Title = updated.Title,
                IsCompleted = updated.IsCompleted
            };
        }

        public async Task<bool> DeleteTaskItemAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
