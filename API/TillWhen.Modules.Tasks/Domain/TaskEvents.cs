using System.Text.Json.Serialization;

namespace TillWhen.Modules.Tasks.Domain;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TaskLinkType
{
    Predecessor,
    Successor,
}

public sealed record TaskCreated(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority,
    Guid? ProjectId,
    TaskItemStatus Status,
    DateTimeOffset CreatedAt);

public sealed record TaskCompleted(Guid TaskId, DateTimeOffset CompletedAt);

public sealed record TaskUpdated(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority);

public sealed record TaskStatusChanged(Guid TaskId, TaskItemStatus Status, string? BlockedReason = null);

public sealed record TaskArchived(Guid TaskId);

public sealed record TaskLinked(Guid TaskId, Guid LinkedTaskId, TaskLinkType LinkType);

public sealed record TaskUnlinked(Guid TaskId, Guid LinkedTaskId);
