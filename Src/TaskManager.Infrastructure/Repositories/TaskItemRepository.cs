using Microsoft.EntityFrameworkCore;
using TaskManager.Core.Entites;
using TaskManager.Core.Enums;
using TaskManager.Core.Interfaces.Repos;
using TaskManager.Infrastructure.Data.Context;
using TaskManager.Infrastructure.Repositories.BaseImplement;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskItemRepository : GenericRepository<TaskItem>, ITaskItemRepository
    {
        private readonly AppDbContext _appContext;

        public TaskItemRepository(AppDbContext context) : base(context)
        {
            _appContext = context;
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(Guid projectId)
        {
            return await _appContext.TaskItems
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(TaskStatusEnum status)
        {
            return await _appContext.TaskItems
                .Where(t => t.Status == status)
                .ToListAsync();
        }
    }
}
