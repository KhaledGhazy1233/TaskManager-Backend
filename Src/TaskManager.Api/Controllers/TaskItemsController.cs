using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.AppMetaData;
using TaskManager.Core.Dtos.TaskItem.Requests;
using TaskManager.Core.Enums;
using TaskManager.Core.Interfaces.Services;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemsController : BaseAppController
    {
        private readonly ITaskItemService _taskItemService;

        public TaskItemsController(ITaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }

        [HttpGet(Router.TaskItem.ListTask)]
        public async Task<IActionResult> GetAllTasks()
        {
            var result = await _taskItemService.GetAllTasksAsync();
            return HandleResult(result);
        }

        [HttpGet(Router.TaskItem.GetByIdTask)]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var result = await _taskItemService.GetTaskByIdAsync(id);
            return HandleResult(result);
        }

        [HttpPost(Router.TaskItem.CreateTask)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskItemDto input)
        {
            var result = await _taskItemService.CreateTaskAsync(input);
            return HandleResult(result);
        }

        [HttpPut(Router.TaskItem.UpdateTask)]
        public async Task<IActionResult> UpdateTask([FromRoute] Guid id, [FromBody] UpdateTaskItemDto input)
        {
            var result = await _taskItemService.UpdateTaskAsync(id, input);
            return HandleResult(result);
        }

        [HttpDelete(Router.TaskItem.DeleteTask)]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var result = await _taskItemService.DeleteTaskAsync(id);
            return HandleResult(result);
        }

        [HttpGet(Router.TaskItem.GetByProjectId)]
        public async Task<IActionResult> GetTasksByProjectId(Guid projectId)
        {
            var result = await _taskItemService.GetTasksByProjectIdAsync(projectId);
            return HandleResult(result);
        }

        [HttpGet(Router.TaskItem.GetByStatus)]
        public async Task<IActionResult> GetTasksByStatus(TaskStatusEnum status)
        {
            var result = await _taskItemService.GetTasksByStatusAsync(status);
            return HandleResult(result);
        }

        [HttpPatch(Router.TaskItem.UpdateToggleStatus)]
        public async Task<IActionResult> UpdateTaskStatus([FromRoute] Guid id, [FromForm] TaskStatusEnum newStatus)
        {
            var result = await _taskItemService.UpdateTaskStatusAsync(id, newStatus);
            return HandleResult(result);
        }
    }
}
