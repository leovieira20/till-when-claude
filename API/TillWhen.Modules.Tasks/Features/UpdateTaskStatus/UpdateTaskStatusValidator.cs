using FastEndpoints;
using FluentValidation;
using TillWhen.Modules.Tasks.Domain;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

public sealed class UpdateTaskStatusValidator : Validator<UpdateTaskStatusRequest>
{
    public UpdateTaskStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEqual(TaskItemStatus.Done)
            .WithMessage("Status must be Backlog or InProgress; use the complete endpoint to mark a task Done.");
    }
}
