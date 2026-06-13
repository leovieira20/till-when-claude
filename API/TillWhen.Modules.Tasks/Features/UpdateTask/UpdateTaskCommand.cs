using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTask;

public sealed record UpdateTaskCommand(Guid TaskId, string Name, double EstimateHours, double AllowanceHours, int Priority)
    : ICommand<Result<UpdateTaskResult, UpdateTaskError>>;

public sealed record UpdateTaskResult(Guid TaskId, string Name, double EstimateHours, double AllowanceHours, int Priority);
