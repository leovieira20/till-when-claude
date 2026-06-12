using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

public sealed record CreateTaskCommand(string Name, double EstimateHours, double AllowanceHours)
    : ICommand<Result<CreateTaskResult, CreateTaskError>>;

public sealed record CreateTaskResult(Guid TaskId);
