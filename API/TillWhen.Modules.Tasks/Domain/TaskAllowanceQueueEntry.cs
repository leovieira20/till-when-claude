using System.Text.Json.Serialization;

namespace TillWhen.Modules.Tasks.Domain;

/// <summary>
/// Read model backing the Task Allowance Queue. Maintained in its own collection by
/// <see cref="Features.TaskAllowanceQueue.TaskAllowanceQueueSubscription"/>, which projects
/// the <see cref="TaskAggregate"/> event stream: an entry is added when a task is created
/// and removed once it is completed.
/// </summary>
public sealed class TaskAllowanceQueueEntry
{
    [JsonInclude]
    public Guid Id { get; private set; }

    [JsonInclude]
    public string Name { get; private set; } = string.Empty;

    [JsonInclude]
    public double EstimateHours { get; private set; }

    [JsonInclude]
    public double AllowanceHours { get; private set; }

    [JsonInclude]
    public int Priority { get; private set; }

    [JsonInclude]
    public DateTimeOffset CreatedAt { get; private set; }

    public static TaskAllowanceQueueEntry Create(TaskCreated @event) => new()
    {
        Id = @event.TaskId,
        Name = @event.Name,
        EstimateHours = @event.EstimateHours,
        AllowanceHours = @event.AllowanceHours,
        Priority = @event.Priority,
        CreatedAt = @event.CreatedAt,
    };

    public void Apply(TaskUpdated @event)
    {
        Name = @event.Name;
        EstimateHours = @event.EstimateHours;
        AllowanceHours = @event.AllowanceHours;
        Priority = @event.Priority;
    }
}
