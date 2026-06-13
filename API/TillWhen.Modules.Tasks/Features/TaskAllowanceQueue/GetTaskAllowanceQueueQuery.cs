using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

public sealed record GetTaskAllowanceQueueQuery : ICommand<Result<TaskAllowanceQueueResult, GetTaskAllowanceQueueError>>;

public sealed record TaskAllowanceQueueItem(Guid TaskId, string Name, double EstimateHours, double AllowanceHours, int Priority);

public sealed record TaskAllowanceQueueGroup(DateOnly Date, IReadOnlyList<TaskAllowanceQueueItem> Tasks);

public sealed record TaskAllowanceQueueResult(IReadOnlyList<TaskAllowanceQueueGroup> Groups);
