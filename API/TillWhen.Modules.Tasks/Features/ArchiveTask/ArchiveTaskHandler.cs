using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.ArchiveTask;

public sealed class ArchiveTaskHandler(IDocumentSession session)
    : ICommandHandler<ArchiveTaskCommand, Result<ArchiveTaskResult, ArchiveTaskError>>
{
    public async Task<Result<ArchiveTaskResult, ArchiveTaskError>> ExecuteAsync(ArchiveTaskCommand command, CancellationToken ct)
    {
        TaskAggregate? task;

        try
        {
            task = await session.Events.AggregateStreamAsync<TaskAggregate>(command.TaskId, token: ct);
        }
        catch (Exception ex)
        {
            return new ArchiveTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null)
        {
            return new ArchiveTaskError.TaskNotFound();
        }

        if (task.Archived)
        {
            return new ArchiveTaskResult();
        }

        try
        {
            session.Events.Append(command.TaskId, task.Archive());
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new ArchiveTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new ArchiveTaskResult();
    }
}
