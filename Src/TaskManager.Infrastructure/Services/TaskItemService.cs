using TaskManager.Core.Common;
using TaskManager.Core.Dtos.TaskItem.Requests;
using TaskManager.Core.Dtos.TaskItem.Responses;
using TaskManager.Core.Entites;
using TaskManager.Core.Enums;
using TaskManager.Core.Interfaces.Repos;
using TaskManager.Core.Interfaces.Services;

namespace TaskManager.Infrastructure.Services
{
    public class TaskItemService : ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository;
        private readonly IProjectRepository _projectRepository;

        public TaskItemService(ITaskItemRepository taskItemRepository, IProjectRepository projectRepository)
        {
            _taskItemRepository = taskItemRepository;
            _projectRepository = projectRepository;
        }

        public async Task<Result<IEnumerable<TaskItemResponseDto>>> GetAllTasksAsync()
        {
            try
            {
                var tasks = await _taskItemRepository.GetAllAsync();
                
                if (tasks == null || !tasks.Any())
                    return Result<IEnumerable<TaskItemResponseDto>>.Success(Enumerable.Empty<TaskItemResponseDto>());

                var response = tasks.Select(MapToResponseDto);
                return Result<IEnumerable<TaskItemResponseDto>>.Success(response);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TaskItemResponseDto>>.Failure($"An error occurred while retrieving tasks: {ex.Message}", 500);
            }
        }

        public async Task<Result<TaskItemResponseDto>> GetTaskByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                return Result<TaskItemResponseDto>.Failure("Invalid task ID provided.", 400);

            try
            {
                var task = await _taskItemRepository.GetByIdAsync(id);
                
                if (task == null)
                    return Result<TaskItemResponseDto>.Failure("Task not found.", 404);

                return Result<TaskItemResponseDto>.Success(MapToResponseDto(task));
            }
            catch (Exception ex)
            {
                return Result<TaskItemResponseDto>.Failure($"An error occurred while retrieving the task: {ex.Message}", 500);
            }
        }

        public async Task<Result<TaskItemResponseDto>> CreateTaskAsync(CreateTaskItemDto dto)
        {
            if (dto == null)
                return Result<TaskItemResponseDto>.Failure("Invalid task data.", 400);

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<TaskItemResponseDto>.Failure("Task title cannot be empty or whitespace.", 400);

            try
            {
                var project = await _projectRepository.GetByIdAsync(dto.ProjectId);
                if (project == null)
                    return Result<TaskItemResponseDto>.Failure($"Associated project with ID '{dto.ProjectId}' was not found.", 404);

                var taskItem = new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = dto.Title.Trim(),
                    Description = dto.Description?.Trim(),
                    Status = dto.Status,
                    DueDate = dto.DueDate,
                    ProjectId = dto.ProjectId
                };

                await _taskItemRepository.AddAsync(taskItem);

                return Result<TaskItemResponseDto>.Success(MapToResponseDto(taskItem));
            }
            catch (Exception ex)
            {
                return Result<TaskItemResponseDto>.Failure($"An error occurred while creating the task: {ex.Message}", 500);
            }
        }

        public async Task<Result<bool>> UpdateTaskAsync(Guid id, UpdateTaskItemDto dto)
        {
            if (id == Guid.Empty)
                return Result<bool>.Failure("Invalid task ID provided.", 400);

            if (dto == null)
                return Result<bool>.Failure("Invalid task data.", 400);

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<bool>.Failure("Task title cannot be empty or whitespace.", 400);

            try
            {
                var task = await _taskItemRepository.GetByIdAsync(id);
                if (task == null)
                    return Result<bool>.Failure("Task not found.", 404);

                task.Title = dto.Title.Trim();
                task.Description = dto.Description?.Trim();
                task.Status = dto.Status;
                task.DueDate = dto.DueDate;

                await _taskItemRepository.UpdateAsync(task);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"An error occurred while updating the task: {ex.Message}", 500);
            }
        }

        public async Task<Result<bool>> DeleteTaskAsync(Guid id)
        {
            if (id == Guid.Empty)
                return Result<bool>.Failure("Invalid task ID provided.", 400);

            try
            {
                var task = await _taskItemRepository.GetByIdAsync(id);
                if (task == null)
                    return Result<bool>.Failure("Task not found.", 404);

                await _taskItemRepository.DeleteAsync(task);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"An error occurred while deleting the task: {ex.Message}", 500);
            }
        }

        public async Task<Result<IEnumerable<TaskItemResponseDto>>> GetTasksByProjectIdAsync(Guid projectId)
        {
            if (projectId == Guid.Empty)
                return Result<IEnumerable<TaskItemResponseDto>>.Failure("Invalid project ID provided.", 400);

            try
            {
                var tasks = await _taskItemRepository.GetTasksByProjectIdAsync(projectId);
                var response = tasks.Select(MapToResponseDto);
                return Result<IEnumerable<TaskItemResponseDto>>.Success(response);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TaskItemResponseDto>>.Failure($"An error occurred while retrieving tasks for the project: {ex.Message}", 500);
            }
        }

        public async Task<Result<IEnumerable<TaskItemResponseDto>>> GetTasksByStatusAsync(TaskStatusEnum status)
        {
            try
            {
                var tasks = await _taskItemRepository.GetTasksByStatusAsync(status);
                var response = tasks.Select(MapToResponseDto);
                return Result<IEnumerable<TaskItemResponseDto>>.Success(response);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TaskItemResponseDto>>.Failure($"An error occurred while filtering tasks by status: {ex.Message}", 500);
            }
        }

        public async Task<Result<bool>> UpdateTaskStatusAsync(Guid id, TaskStatusEnum newStatus)
        {
            if (id == Guid.Empty)
                return Result<bool>.Failure("Invalid task ID provided.", 400);

            if (!Enum.IsDefined(typeof(TaskStatusEnum), newStatus))
                return Result<bool>.Failure("Invalid task status value.", 400);

            try
            {
                var task = await _taskItemRepository.GetByIdAsync(id);
                if (task == null)
                    return Result<bool>.Failure("Task not found.", 404);

                task.Status = newStatus;

                await _taskItemRepository.UpdateAsync(task);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"An error occurred while updating the task status: {ex.Message}", 500);
            }
        }

        #region Private Mapping Methods
        private static TaskItemResponseDto MapToResponseDto(TaskItem task)
        {
            return new TaskItemResponseDto(
                task.Id,
                task.Title,
                task.Description,
                task.Status,
                task.DueDate,
                task.ProjectId
            );
        }
        #endregion
    }
}
