using System.Text.Json.Serialization;

namespace TillWhen.Modules.Tasks.Domain;

/// <summary>
/// Event-sourced aggregate for a task. Marten builds and snapshots this from the
/// <see cref="TaskCreated"/>/<see cref="TaskCompleted"/> stream via <c>Create</c>/<c>Apply</c>.
/// </summary>
public sealed class TaskAggregate
{
    // System.Text.Json (Marten's default serializer) can't populate private setters
    // without [JsonInclude], which would otherwise leave every property at its default
    // value when documents are deserialized for querying.
    [JsonInclude]
    public Guid Id { get; private set; }

    [JsonInclude]
    public long Version { get; private set; }

    [JsonInclude]
    public string Name { get; private set; } = string.Empty;

    [JsonInclude]
    public double EstimateHours { get; private set; }

    [JsonInclude]
    public double AllowanceHours { get; private set; }

    [JsonInclude]
    public int Priority { get; private set; }

    [JsonInclude]
    public TaskItemStatus Status { get; private set; }

    [JsonInclude]
    public string? BlockedReason { get; private set; }

    [JsonInclude]
    public Guid? ProjectId { get; private set; }

    [JsonInclude]
    public bool Archived { get; private set; }

    [JsonInclude]
    public List<TaskLink> Links { get; private set; } = [];

    [JsonInclude]
    public DateTimeOffset CreatedAt { get; private set; }

    [JsonInclude]
    public DateTimeOffset? CompletedAt { get; private set; }

    public static TaskAggregate Create(TaskCreated @event) => new()
    {
        Id = @event.TaskId,
        Name = @event.Name,
        EstimateHours = @event.EstimateHours,
        AllowanceHours = @event.AllowanceHours,
        Priority = @event.Priority,
        ProjectId = @event.ProjectId,
        Status = @event.Status,
        CreatedAt = @event.CreatedAt,
    };

    public void Apply(TaskCompleted @event)
    {
        Status = TaskItemStatus.Done;
        CompletedAt = @event.CompletedAt;
    }

    public void Apply(TaskUpdated @event)
    {
        Name = @event.Name;
        EstimateHours = @event.EstimateHours;
        AllowanceHours = @event.AllowanceHours;
        Priority = @event.Priority;
    }

    public void Apply(TaskStatusChanged @event)
    {
        Status = @event.Status;
        BlockedReason = @event.Status == TaskItemStatus.Blocked ? @event.BlockedReason : null;
    }

    public void Apply(TaskArchived @event)
    {
        Archived = true;
    }

    public void Apply(TaskLinked @event)
    {
        Links.RemoveAll(l => l.TaskId == @event.LinkedTaskId);
        Links.Add(new TaskLink(@event.LinkedTaskId, @event.LinkType));
    }

    public void Apply(TaskUnlinked @event)
    {
        Links.RemoveAll(l => l.TaskId == @event.LinkedTaskId);
    }

    public TaskCompletionResult Complete(DateTimeOffset completedAt)
    {
        if (Status == TaskItemStatus.Done)
        {
            return new TaskCompletionResult.AlreadyDone();
        }

        return new TaskCompletionResult.Completed(new TaskCompleted(Id, completedAt));
    }

    public TaskUpdated Update(string name, double estimateHours, double allowanceHours, int priority)
        => new(Id, name, estimateHours, allowanceHours, priority);

    public TaskStatusChanged ChangeStatus(TaskItemStatus status, string? blockedReason = null) => new(Id, status, blockedReason);

    public TaskArchived Archive() => new(Id);

    public TaskLinked LinkTo(Guid linkedTaskId, TaskLinkType linkType) => new(Id, linkedTaskId, linkType);

    public TaskUnlinked UnlinkFrom(Guid linkedTaskId) => new(Id, linkedTaskId);
}
