using FastEndpoints;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

public sealed record CreateTaskCommand(
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority,
    Guid? ProjectId,
    TaskItemStatus Status)
    : ICommand<Result<CreateTaskResult, CreateTaskError>>;

public sealed record CreateTaskResult(Guid TaskId);
