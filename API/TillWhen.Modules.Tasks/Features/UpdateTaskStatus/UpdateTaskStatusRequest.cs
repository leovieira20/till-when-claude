using TillWhen.Modules.Tasks.Domain;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

public sealed class UpdateTaskStatusRequest
{
    public Guid Id { get; init; }

    public TaskItemStatus Status { get; init; }

    public string? BlockedReason { get; init; }
}

public sealed record UpdateTaskStatusResponse(Guid TaskId, TaskItemStatus Status, string? BlockedReason);
