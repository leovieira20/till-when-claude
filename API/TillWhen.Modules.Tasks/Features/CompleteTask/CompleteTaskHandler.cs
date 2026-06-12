using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CompleteTask;

public sealed class CompleteTaskHandler(IDocumentSession session)
    : ICommandHandler<CompleteTaskCommand, Result<CompleteTaskResult, CompleteTaskError>>
{
    public Task<Result<CompleteTaskResult, CompleteTaskError>> ExecuteAsync(CompleteTaskCommand command, CancellationToken ct)
    {
        return LoadTaskAsync(command.TaskId, ct)
            .Then(CompleteTask)
            .Then(@event => AppendCompletionAsync(command.TaskId, @event, ct));
    }

    private async Task<Result<TaskAggregate, CompleteTaskError>> LoadTaskAsync(Guid taskId, CancellationToken ct)
    {
        try
        {
            var task = await session.Events.AggregateStreamAsync<TaskAggregate>(taskId, token: ct);

            if (task is null)
            {
                return new CompleteTaskError.TaskNotFound();
            }

            return task;
        }
        catch (Exception ex)
        {
            return new CompleteTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }
    }

    private Result<TaskCompleted, CompleteTaskError> CompleteTask(TaskAggregate task)
    {
        var completion = task.Complete(DateTimeOffset.UtcNow);

        return completion.Then<Result<TaskCompleted, CompleteTaskError>>(
            completed => completed.Event,
            alreadyDone => new CompleteTaskError.TaskAlreadyDone());
    }

    private async Task<Result<CompleteTaskResult, CompleteTaskError>> AppendCompletionAsync(Guid taskId, TaskCompleted @event, CancellationToken ct)
    {
        try
        {
            session.Events.Append(taskId, @event);
            await session.SaveChangesAsync(ct);

            return new CompleteTaskResult();
        }
        catch (Exception ex)
        {
            return new CompleteTaskError.Infrastructure(new InfrastructureError(ex.Message));
        }
    }
}
