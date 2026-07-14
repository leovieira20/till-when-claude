namespace TillWhen.Modules.Projects.Features.CreateProject;

public sealed class CreateProjectRequest
{
    public string Name { get; init; } = string.Empty;
}

public sealed record CreateProjectResponse(Guid ProjectId, string Name, DateTimeOffset CreatedAt);
