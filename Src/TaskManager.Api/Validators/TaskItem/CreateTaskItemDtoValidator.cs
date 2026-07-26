using FluentValidation;
using TaskManager.Core.Dtos.TaskItem.Requests;

namespace TaskManager.Api.Validators.TaskItem
{
    public class CreateTaskItemDtoValidator : AbstractValidator<CreateTaskItemDto>
    {
        public CreateTaskItemDtoValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Task title is required.")
                .MaximumLength(150).WithMessage("Task title must not exceed 150 characters.");

            RuleFor(t => t.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(t => t.Status)
                .IsInEnum().WithMessage("Invalid task status value.");

            RuleFor(t => t.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.");

            RuleFor(t => t.ProjectId)
                .NotEmpty().WithMessage("Project ID is required.");
        }
    }
}
