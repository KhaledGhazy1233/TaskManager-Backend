using TaskManager.Core.Enums;

namespace TaskManager.Core.Dtos.TaskItem.Requests
{
    public record CreateTaskItemDto(
        string Title,
        string? Description,
        TaskStatusEnum Status,
        DateTime DueDate,
        Guid ProjectId
    );
}
