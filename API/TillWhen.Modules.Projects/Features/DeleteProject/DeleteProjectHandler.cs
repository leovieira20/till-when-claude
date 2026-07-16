using FastEndpoints;
using Marten;
using TillWhen.Modules.Projects.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.DeleteProject;

public sealed class DeleteProjectHandler(IDocumentSession session)
    : ICommandHandler<DeleteProjectCommand, Result<DeleteProjectResult, DeleteProjectError>>
{
    public async Task<Result<DeleteProjectResult, DeleteProjectError>> ExecuteAsync(DeleteProjectCommand command, CancellationToken ct)
    {
        ProjectAggregate? project;

        try
        {
            project = await session.Events.AggregateStreamAsync<ProjectAggregate>(command.ProjectId, token: ct);
        }
        catch (Exception ex)
        {
            return new DeleteProjectError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (project is null)
        {
            return new DeleteProjectError.ProjectNotFound();
        }

        if (project.Deleted)
        {
            return new DeleteProjectResult();
        }

        try
        {
            session.Events.Append(command.ProjectId, project.Delete());
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new DeleteProjectError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new DeleteProjectResult();
    }
}
