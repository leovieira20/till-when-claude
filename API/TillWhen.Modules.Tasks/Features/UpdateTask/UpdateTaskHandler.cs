using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTask;

public sealed class UpdateTaskHandler(IDocumentSession session)
    : ICommandHandler<UpdateTaskCommand, Result<UpdateTaskResult, UpdateTaskError>>
{
    public async Task<Result<UpdateTaskResult, UpdateTaskError>> ExecuteAsync(UpdateTaskCommand command, CancellationToken ct)
    {
        TaskAggregate? task;

        try
        {
            task = await session.Events.AggregateStreamAsync<TaskAggregate>(command.TaskId, token: ct);
        }
        catch (Exception ex)
        {
            return new UpdateTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null)
        {
            return new UpdateTaskError.TaskNotFound();
        }

        var updated = task.Update(command.Name, command.EstimateHours, command.AllowanceHours, command.Priority);

        try
        {
            session.Events.Append(command.TaskId, updated);
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return new UpdateTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new UpdateTaskResult(command.TaskId, updated.Name, updated.EstimateHours, updated.AllowanceHours, updated.Priority);
    }
}
