using Microsoft.EntityFrameworkCore;
using TaskManager.Core.Entites;
using TaskManager.Core.Interfaces.Repos;
using TaskManager.Infrastructure.Data.Context;
using TaskManager.Infrastructure.Repositories.BaseImplement;

namespace TaskManager.Infrastructure.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        private readonly AppDbContext _appContext;

        public ProjectRepository(AppDbContext context) : base(context)
        {
            _appContext = context;
        }

        public async Task<Project?> GetProjectWithTasksAsync(Guid id)
        {
            return await _appContext.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
