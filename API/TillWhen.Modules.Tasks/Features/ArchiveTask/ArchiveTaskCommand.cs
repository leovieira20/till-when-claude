using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.ArchiveTask;

public sealed record ArchiveTaskCommand(Guid TaskId) : ICommand<Result<ArchiveTaskResult, ArchiveTaskError>>;

public sealed record ArchiveTaskResult;
