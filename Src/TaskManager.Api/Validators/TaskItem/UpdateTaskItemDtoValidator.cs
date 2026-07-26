using FluentValidation;
using TaskManager.Core.Dtos.TaskItem.Requests;

namespace TaskManager.Api.Validators.TaskItem
{
    public class UpdateTaskItemDtoValidator : AbstractValidator<UpdateTaskItemDto>
    {
        public UpdateTaskItemDtoValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Task title is required.")
                .MaximumLength(150).WithMessage("Task title must not exceed 150 characters.");

            RuleFor(t => t.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(t => t.Status)
                .IsInEnum().WithMessage("Invalid task status value.");

            RuleFor(t => t.DueDate)
                .NotEmpty().WithMessage("Due date is required.");
        }
    }
}
