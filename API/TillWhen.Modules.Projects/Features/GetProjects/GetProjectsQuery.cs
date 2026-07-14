using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.GetProjects;

public sealed record GetProjectsQuery : ICommand<Result<GetProjectsResult, GetProjectsError>>;

public sealed record ProjectSummary(Guid ProjectId, string Name, DateTimeOffset CreatedAt);

public sealed record GetProjectsResult(IReadOnlyList<ProjectSummary> Projects);
