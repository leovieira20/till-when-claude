using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

public sealed class LinkTasksHandler(IDocumentSession session)
    : ICommandHandler<LinkTasksCommand, Result<LinkTasksResult, LinkTasksError>>
{
    public async Task<Result<LinkTasksResult, LinkTasksError>> ExecuteAsync(LinkTasksCommand command, CancellationToken ct)
    {
        if (command.TaskId == command.LinkedTaskId)
        {
            return new LinkTasksError.SameTask();
        }

        TaskAggregate? task;
        TaskAggregate? linkedTask;

        try
        {
            task = await session.Events.AggregateStreamAsync<TaskAggregate>(command.TaskId, token: ct);
            linkedTask = await session.Events.AggregateStreamAsync<TaskAggregate>(command.LinkedTaskId, token: ct);
        }
        catch (Exception ex)
        {
            return new LinkTasksError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null || linkedTask is null)
        {
            return new LinkTasksError.TaskNotFound();
        }

        if (task.Links.Any(l => l.TaskId == command.LinkedTaskId))
        {
            return new LinkTasksResult();
        }

        try
        {
            session.Events.Append(command.TaskId, task.LinkTo(command.LinkedTaskId, command.LinkType));
            session.Events.Append(command.LinkedTaskId, linkedTask.LinkTo(command.TaskId, command.LinkType.Invert()));
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new LinkTasksError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new LinkTasksResult();
    }
}
