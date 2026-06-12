using JasperFx.Events.Projections;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

namespace TillWhen.Modules.Tasks;

/// <summary>
/// Entry point for wiring this module's Marten projections and subscriptions into the host's
/// document store.
/// </summary>
public static class TasksModule
{
    public static StoreOptions ApplyTasksModule(this StoreOptions options)
    {
        options.Projections.Snapshot<TaskAggregate>(SnapshotLifecycle.Inline);

        options.Events.Subscribe(new TaskAllowanceQueueSubscription());

        return options;
    }
}
