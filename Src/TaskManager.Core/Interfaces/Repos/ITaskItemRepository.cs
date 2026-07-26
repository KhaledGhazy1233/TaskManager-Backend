using TaskManager.Core.Entites;
using TaskManager.Core.Enums;
using TaskManager.Core.Interfaces.Repos.BaseRepo;

namespace TaskManager.Core.Interfaces.Repos
{
    public interface ITaskItemRepository : IGenericRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(Guid projectId);
        Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(TaskStatusEnum status);
    }
}
