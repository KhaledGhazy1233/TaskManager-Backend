using TaskManager.Core.Common;
using TaskManager.Core.Dtos.Project.Requests;
using TaskManager.Core.Dtos.Project.Responses;
using TaskManager.Core.Entites;
using TaskManager.Core.Interfaces.Repos;
using TaskManager.Core.Interfaces.Services;

namespace TaskManager.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<Result<IEnumerable<ProjectResponseDto>>> GetAllProjectsAsync()
        {
            try
            {
                var projects = await _projectRepository.GetAllAsync();
                
                if (projects == null || !projects.Any())
                    return Result<IEnumerable<ProjectResponseDto>>.Success(Enumerable.Empty<ProjectResponseDto>());

                var response = projects.Select(MapToResponseDto);
                return Result<IEnumerable<ProjectResponseDto>>.Success(response);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<ProjectResponseDto>>.Failure($"An error occurred while retrieving projects: {ex.Message}", 500);
            }
        }

        public async Task<Result<ProjectResponseDto>> GetProjectByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                return Result<ProjectResponseDto>.Failure("Invalid project ID provided.", 400);

            try
            {
                var project = await _projectRepository.GetProjectWithTasksAsync(id);
                
                if (project == null)
                    return Result<ProjectResponseDto>.Failure("Project not found.", 404);

                return Result<ProjectResponseDto>.Success(MapToResponseDto(project));
            }
            catch (Exception ex)
            {
                return Result<ProjectResponseDto>.Failure($"An error occurred while retrieving the project: {ex.Message}", 500);
            }
        }

        public async Task<Result<ProjectResponseDto>> CreateProjectAsync(CreateProjectDto dto)
        {
            if (dto == null)
                return Result<ProjectResponseDto>.Failure("Invalid project data.", 400);

            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<ProjectResponseDto>.Failure("Project name cannot be empty or whitespace.", 400);

            try
            {
                var existingProjects = await _projectRepository.GetAllAsync();
                if (existingProjects.Any(p => p.Name.Equals(dto.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                    return Result<ProjectResponseDto>.Failure($"A project with the name '{dto.Name}' already exists.", 400);

                var project = new Project
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim(),
                    CreatedAt = DateTime.UtcNow
                };

                await _projectRepository.AddAsync(project);

                return Result<ProjectResponseDto>.Success(MapToResponseDto(project));
            }
            catch (Exception ex)
            {
                return Result<ProjectResponseDto>.Failure($"An error occurred while creating the project: {ex.Message}", 500);
            }
        }

        public async Task<Result<bool>> UpdateProjectAsync(Guid id, UpdateProjectDto dto)
        {
            if (id == Guid.Empty)
                return Result<bool>.Failure("Invalid project ID provided.", 400);

            if (dto == null)
                return Result<bool>.Failure("Invalid project data.", 400);

            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<bool>.Failure("Project name cannot be empty or whitespace.", 400);

            try
            {
                var project = await _projectRepository.GetByIdAsync(id);
                if (project == null)
                    return Result<bool>.Failure("Project not found.", 404);

                var allProjects = await _projectRepository.GetAllAsync();
                if (allProjects.Any(p => p.Id != id && p.Name.Equals(dto.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                    return Result<bool>.Failure($"Another project with the name '{dto.Name}' already exists.", 400);

                project.Name = dto.Name.Trim();
                project.Description = dto.Description?.Trim();

                await _projectRepository.UpdateAsync(project);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"An error occurred while updating the project: {ex.Message}", 500);
            }
        }

        public async Task<Result<bool>> DeleteProjectAsync(Guid id)
        {
            if (id == Guid.Empty)
                return Result<bool>.Failure("Invalid project ID provided.", 400);

            try
            {
                var project = await _projectRepository.GetByIdAsync(id);
                if (project == null)
                    return Result<bool>.Failure("Project not found.", 404);

                await _projectRepository.DeleteAsync(project);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"An error occurred while deleting the project: {ex.Message}", 500);
            }
        }

        #region Private Mapping Methods
        private static ProjectResponseDto MapToResponseDto(Project project)
        {
            return new ProjectResponseDto(
                project.Id,
                project.Name,
                project.Description,
                project.CreatedAt
            );
        }
        #endregion
    }
}
