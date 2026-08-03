using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

public sealed class UpdateTaskStatusHandler(IDocumentSession session)
    : ICommandHandler<UpdateTaskStatusCommand, Result<UpdateTaskStatusResult, UpdateTaskStatusError>>
{
    public async Task<Result<UpdateTaskStatusResult, UpdateTaskStatusError>> ExecuteAsync(UpdateTaskStatusCommand command, CancellationToken ct)
    {
        TaskAggregate? task;

        try
        {
            task = await session.Events.AggregateStreamAsync<TaskAggregate>(command.TaskId, token: ct);
        }
        catch (Exception ex)
        {
            return new UpdateTaskStatusError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null)
        {
            return new UpdateTaskStatusError.TaskNotFound();
        }

        if (task.Status == TaskItemStatus.Done)
        {
            return new UpdateTaskStatusError.TaskAlreadyDone();
        }

        var changed = task.ChangeStatus(command.Status, command.BlockedReason);

        try
        {
            session.Events.Append(command.TaskId, changed);
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new UpdateTaskStatusError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new UpdateTaskStatusResult(command.TaskId, changed.Status, changed.BlockedReason);
    }
}
