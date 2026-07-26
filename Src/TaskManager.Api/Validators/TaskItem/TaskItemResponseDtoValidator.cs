using FluentValidation;
using TaskManager.Core.Dtos.TaskItem.Responses;

namespace TaskManager.Api.Validators.TaskItem
{
    public class TaskItemResponseDtoValidator : AbstractValidator<TaskItemResponseDto>
    {
        public TaskItemResponseDtoValidator()
        {
            RuleFor(t => t.Id)
                .NotEmpty().WithMessage("Task ID is required.");

            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Task title is required.");

            RuleFor(t => t.ProjectId)
                .NotEmpty().WithMessage("Project ID is required.");
        }
    }
}
