using TaskManager.Core.Common;
using TaskManager.Core.Dtos.Project.Requests;
using TaskManager.Core.Dtos.Project.Responses;

namespace TaskManager.Core.Interfaces.Services
{
    public interface IProjectService
    {
        Task<Result<IEnumerable<ProjectResponseDto>>> GetAllProjectsAsync();
        Task<Result<ProjectResponseDto>> GetProjectByIdAsync(Guid id);
        Task<Result<ProjectResponseDto>> CreateProjectAsync(CreateProjectDto dto);
        Task<Result<bool>> UpdateProjectAsync(Guid id, UpdateProjectDto dto);
        Task<Result<bool>> DeleteProjectAsync(Guid id);
    }
}
