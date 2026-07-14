namespace TillWhen.Modules.Projects.Domain;

public sealed record ProjectCreated(Guid ProjectId, string Name, DateTimeOffset CreatedAt);
