namespace TaskManager.Core.Dtos.Project.Responses
{
    public record ProjectResponseDto(Guid Id, string Name, string? Description, DateTime CreatedAt);
}
