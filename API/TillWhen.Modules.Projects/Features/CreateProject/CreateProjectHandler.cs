using FastEndpoints;
using Marten;
using TillWhen.Modules.Projects.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.CreateProject;

public sealed class CreateProjectHandler(IDocumentSession session)
    : ICommandHandler<CreateProjectCommand, Result<CreateProjectResult, CreateProjectError>>
{
    public async Task<Result<CreateProjectResult, CreateProjectError>> ExecuteAsync(CreateProjectCommand command, CancellationToken ct)
    {
        var projectId = Guid.NewGuid();
        var createdAt = DateTimeOffset.UtcNow;
        var projectCreated = new ProjectCreated(projectId, command.Name, createdAt);

        try
        {
            session.Events.StartStream<ProjectAggregate>(projectId, projectCreated);
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            CreateProjectError error = new CreateProjectError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        return new CreateProjectResult(projectId, command.Name, createdAt);
    }
}
