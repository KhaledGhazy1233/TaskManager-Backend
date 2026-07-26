using TaskManager.Core.Enums;

namespace TaskManager.Core.Dtos.TaskItem.Requests
{
    public record UpdateTaskItemDto(
        string Title,
        string? Description,
        TaskStatusEnum Status,
        DateTime DueDate
    );
}
