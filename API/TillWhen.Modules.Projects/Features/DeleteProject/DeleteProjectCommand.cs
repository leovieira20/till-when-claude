using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.DeleteProject;

public sealed record DeleteProjectCommand(Guid ProjectId) : ICommand<Result<DeleteProjectResult, DeleteProjectError>>;

public sealed record DeleteProjectResult;
