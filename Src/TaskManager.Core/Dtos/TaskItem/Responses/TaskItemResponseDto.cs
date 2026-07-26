using TaskManager.Core.Enums;

namespace TaskManager.Core.Dtos.TaskItem.Responses
{
    public record TaskItemResponseDto(
        Guid Id,
        string Title,
        string? Description,
        TaskStatusEnum Status,
        DateTime DueDate,
        Guid ProjectId
    );
}
