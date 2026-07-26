using TaskManager.Core.Common;
using TaskManager.Core.Dtos.TaskItem.Requests;
using TaskManager.Core.Dtos.TaskItem.Responses;
using TaskManager.Core.Enums;

namespace TaskManager.Core.Interfaces.Services
{
    public interface ITaskItemService
    {
        Task<Result<IEnumerable<TaskItemResponseDto>>> GetAllTasksAsync();
        Task<Result<TaskItemResponseDto>> GetTaskByIdAsync(Guid id);
        Task<Result<TaskItemResponseDto>> CreateTaskAsync(CreateTaskItemDto dto);
        Task<Result<bool>> UpdateTaskAsync(Guid id, UpdateTaskItemDto dto);
        Task<Result<bool>> DeleteTaskAsync(Guid id);
        Task<Result<IEnumerable<TaskItemResponseDto>>> GetTasksByProjectIdAsync(Guid projectId);
        Task<Result<IEnumerable<TaskItemResponseDto>>> GetTasksByStatusAsync(TaskStatusEnum status);
        Task<Result<bool>> UpdateTaskStatusAsync(Guid id, TaskStatusEnum newStatus);
    }
}
