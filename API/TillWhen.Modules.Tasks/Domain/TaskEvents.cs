namespace TillWhen.Modules.Tasks.Domain;

public sealed record TaskCreated(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    DateTimeOffset CreatedAt);

public sealed record TaskCompleted(Guid TaskId, DateTimeOffset CompletedAt);
