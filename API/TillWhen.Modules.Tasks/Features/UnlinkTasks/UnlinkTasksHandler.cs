using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UnlinkTasks;

public sealed class UnlinkTasksHandler(IDocumentSession session)
    : ICommandHandler<UnlinkTasksCommand, Result<UnlinkTasksResult, UnlinkTasksError>>
{
    public async Task<Result<UnlinkTasksResult, UnlinkTasksError>> ExecuteAsync(UnlinkTasksCommand command, CancellationToken ct)
    {
        TaskAggregate? task;
        TaskAggregate? linkedTask;

        try
        {
            task = await session.Events.AggregateStreamAsync<TaskAggregate>(command.TaskId, token: ct);
            linkedTask = await session.Events.AggregateStreamAsync<TaskAggregate>(command.LinkedTaskId, token: ct);
        }
        catch (Exception ex)
        {
            return new UnlinkTasksError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null || linkedTask is null)
        {
            return new UnlinkTasksError.TaskNotFound();
        }

        try
        {
            session.Events.Append(command.TaskId, task.UnlinkFrom(command.LinkedTaskId));
            session.Events.Append(command.LinkedTaskId, linkedTask.UnlinkFrom(command.TaskId));
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new UnlinkTasksError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new UnlinkTasksResult();
    }
}
