using FastEndpoints;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

public sealed record LinkTasksCommand(Guid TaskId, Guid LinkedTaskId, TaskLinkType LinkType) : ICommand<Result<LinkTasksResult, LinkTasksError>>;

public sealed record LinkTasksResult;
