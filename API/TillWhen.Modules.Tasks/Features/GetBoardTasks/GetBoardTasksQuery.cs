using FastEndpoints;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetBoardTasks;

public sealed record GetBoardTasksQuery : ICommand<Result<GetBoardTasksResult, GetBoardTasksError>>;

public sealed record BoardTaskSummary(
    Guid TaskId,
    string Name,
    Guid ProjectId,
    TaskItemStatus Status,
    int Priority,
    IReadOnlyList<TaskLink> Links,
    string? BlockedReason);

public sealed record GetBoardTasksResult(IReadOnlyList<BoardTaskSummary> Tasks);
