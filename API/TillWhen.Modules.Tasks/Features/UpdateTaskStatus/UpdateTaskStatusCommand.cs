using FastEndpoints;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

public sealed record UpdateTaskStatusCommand(Guid TaskId, TaskItemStatus Status, string? BlockedReason = null)
    : ICommand<Result<UpdateTaskStatusResult, UpdateTaskStatusError>>;

public sealed record UpdateTaskStatusResult(Guid TaskId, TaskItemStatus Status, string? BlockedReason);
