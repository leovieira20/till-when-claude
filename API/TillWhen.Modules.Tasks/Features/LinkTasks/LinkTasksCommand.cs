using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

public sealed record LinkTasksCommand(Guid TaskId, Guid LinkedTaskId) : ICommand<Result<LinkTasksResult, LinkTasksError>>;

public sealed record LinkTasksResult;
