using FluentValidation;
using WorkspaceHub.Application.Features.Tasks.Commands;

namespace WorkspaceHub.Application.Features.Tasks.Validators;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Task title is required.")
            .MaximumLength(200).WithMessage("Task title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Priority)
            .Must(BeAValidPriority).WithMessage("Priority must be Low, Medium, High, or Critical.");

        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Due date cannot be in the past.")
            .When(x => x.DueDate.HasValue);
    }

    private static bool BeAValidPriority(string priority)
    {
        return Enum.TryParse<Domain.Entities.TaskPriority>(priority, true, out _);
    }
}
