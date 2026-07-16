using System.Text.Json.Serialization;

namespace TillWhen.Modules.Projects.Domain;

/// <summary>
/// Event-sourced aggregate for a project. Marten builds and snapshots this from the
/// <see cref="ProjectCreated"/> stream via <c>Create</c>.
/// </summary>
public sealed class ProjectAggregate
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
    public DateTimeOffset CreatedAt { get; private set; }

    [JsonInclude]
    public bool Deleted { get; private set; }

    public static ProjectAggregate Create(ProjectCreated @event) => new()
    {
        Id = @event.ProjectId,
        Name = @event.Name,
        CreatedAt = @event.CreatedAt,
    };

    public void Apply(ProjectDeleted @event)
    {
        Deleted = true;
    }

    public ProjectDeleted Delete() => new(Id);
}
