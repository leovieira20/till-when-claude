using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UnlinkTasks;

public sealed record UnlinkTasksCommand(Guid TaskId, Guid LinkedTaskId) : ICommand<Result<UnlinkTasksResult, UnlinkTasksError>>;

public sealed record UnlinkTasksResult;
