using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.AppMetaData;
using TaskManager.Core.Dtos.Project.Requests;
using TaskManager.Core.Interfaces.Services;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : BaseAppController
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet(Router.Project.ListProject)]
        public async Task<IActionResult> GetAllProjects()
        {
            var result = await _projectService.GetAllProjectsAsync();
            return HandleResult(result);
        }

        [HttpGet(Router.Project.GetByIdProject)]
        public async Task<IActionResult> GetProjectById(Guid id)
        {
            var result = await _projectService.GetProjectByIdAsync(id);
            return HandleResult(result);
        }

        [HttpPost(Router.Project.CreateProject)]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto input)
        {
            var result = await _projectService.CreateProjectAsync(input);
            return HandleResult(result);
        }

        [HttpPut(Router.Project.UpdateProject)]
        public async Task<IActionResult> UpdateProject([FromRoute] Guid id, [FromBody] UpdateProjectDto input)
        {
            var result = await _projectService.UpdateProjectAsync(id, input);
            return HandleResult(result);
        }

        [HttpDelete(Router.Project.DeleteProject)]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            var result = await _projectService.DeleteProjectAsync(id);
            return HandleResult(result);
        }
    }
}
