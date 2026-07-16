using FastEndpoints;
using Marten;
using TillWhen.Modules.Projects.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.GetProjects;

public sealed class GetProjectsHandler(IQuerySession session)
    : ICommandHandler<GetProjectsQuery, Result<GetProjectsResult, GetProjectsError>>
{
    public async Task<Result<GetProjectsResult, GetProjectsError>> ExecuteAsync(GetProjectsQuery command, CancellationToken ct)
    {
        IReadOnlyList<ProjectAggregate> projects;

        try
        {
            projects = await session.Query<ProjectAggregate>().Where(p => !p.Deleted).ToListAsync(token: ct);
        }
        catch (Exception ex)
        {
            GetProjectsError error = new GetProjectsError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        var ordered = projects
            .OrderBy(p => p.CreatedAt)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.CreatedAt))
            .ToList();

        return new GetProjectsResult(ordered);
    }
}
