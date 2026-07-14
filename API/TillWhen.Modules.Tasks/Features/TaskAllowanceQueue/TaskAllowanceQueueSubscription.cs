using JasperFx.Events.Daemon;
using JasperFx.Events.Projections;
using Marten;
using Marten.Subscriptions;
using TillWhen.Modules.Tasks.Domain;

namespace TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

/// <summary>
/// Async subscription that projects the <see cref="TaskAggregate"/> event stream into the
/// <see cref="TaskAllowanceQueueEntry"/> collection backing the Task Allowance Queue: an
/// entry is added when a task is created and removed once it is completed.
/// </summary>
public sealed class TaskAllowanceQueueSubscription : SubscriptionBase
{
    public TaskAllowanceQueueSubscription()
    {
        Name = "TaskAllowanceQueue";
        IncludeType<TaskCreated>();
        IncludeType<TaskCompleted>();
        IncludeType<TaskUpdated>();
        IncludeType<TaskArchived>();
    }

    public override async Task<IChangeListener> ProcessEventsAsync(
        EventRange page,
        ISubscriptionController controller,
        IDocumentOperations operations,
        CancellationToken cancellationToken)
    {
        foreach (var e in page.Events)
        {
            switch (e.Data)
            {
                case TaskCreated created:
                    operations.Store(TaskAllowanceQueueEntry.Create(created));
                    break;

                case TaskCompleted completed:
                    operations.Delete<TaskAllowanceQueueEntry>(completed.TaskId);
                    break;

                case TaskArchived archived:
                    operations.Delete<TaskAllowanceQueueEntry>(archived.TaskId);
                    break;

                case TaskUpdated updated:
                    var entry = await operations.LoadAsync<TaskAllowanceQueueEntry>(updated.TaskId, cancellationToken);
                    if (entry is not null)
                    {
                        entry.Apply(updated);
                        operations.Store(entry);
                    }

                    break;
            }
        }

        return null!;
    }
}
