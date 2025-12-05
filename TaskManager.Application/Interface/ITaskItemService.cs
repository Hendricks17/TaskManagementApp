using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Dto;

namespace TaskManagement.Application.Interface
{
    public interface ITaskItemService
    {
        Task<IEnumerable<TaskItemDto>> GetAllTaskItemsAsync();
        Task<TaskItemDto?> GetTaskItemByIdAsync(int id);
        Task<TaskItemDto> CreateTaskItemAsync(TaskItemDto taskItemDto);
        Task<TaskItemDto?> UpdateTaskItemAsync(int id, TaskItemDto taskItemDto);
        Task<bool> DeleteTaskItemAsync(int id);
    }
}
