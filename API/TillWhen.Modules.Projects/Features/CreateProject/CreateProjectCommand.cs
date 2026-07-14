using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.CreateProject;

public sealed record CreateProjectCommand(string Name) : ICommand<Result<CreateProjectResult, CreateProjectError>>;

public sealed record CreateProjectResult(Guid ProjectId, string Name, DateTimeOffset CreatedAt);
