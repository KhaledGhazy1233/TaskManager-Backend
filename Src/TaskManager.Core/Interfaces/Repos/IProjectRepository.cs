using TaskManager.Core.Entites;
using TaskManager.Core.Interfaces.Repos.BaseRepo;

namespace TaskManager.Core.Interfaces.Repos
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<Project?> GetProjectWithTasksAsync(Guid id);
    }
}
