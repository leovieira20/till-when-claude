namespace TillWhen.Modules.Tasks.Domain;

public sealed record TaskCreated(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority,
    DateTimeOffset CreatedAt);

public sealed record TaskCompleted(Guid TaskId, DateTimeOffset CompletedAt);

public sealed record TaskUpdated(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority);
