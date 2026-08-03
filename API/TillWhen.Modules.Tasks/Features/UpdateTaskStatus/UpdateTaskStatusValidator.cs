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
            .WithMessage("Status must be Backlog, InProgress, Blocked, or Cancelled; use the complete endpoint to mark a task Done.");

        RuleFor(x => x.BlockedReason)
            .NotEmpty()
            .WithMessage("A reason is required to mark a task Blocked.")
            .When(x => x.Status == TaskItemStatus.Blocked);
    }
}
