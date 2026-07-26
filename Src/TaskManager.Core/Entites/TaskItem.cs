using TaskManager.Core.Enums;

namespace TaskManager.Core.Entites
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskStatusEnum Status { get; set; } = TaskStatusEnum.ToDo;
        public DateTime DueDate { get; set; }

        // Foreign Key
        public Guid ProjectId { get; set; }

        // Navigation Property
        public Project Project { get; set; } = null!;
    }
}
