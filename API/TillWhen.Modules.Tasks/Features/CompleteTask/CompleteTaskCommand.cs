using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CompleteTask;

public sealed record CompleteTaskCommand(Guid TaskId) : ICommand<Result<CompleteTaskResult, CompleteTaskError>>;

public sealed record CompleteTaskResult;
