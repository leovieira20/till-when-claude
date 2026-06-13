namespace TillWhen.Tasks.BddTests.Support;

/// <summary>
/// Tracks the tasks created during a scenario, mapping the logical names used in feature
/// files to the unique names sent to the Api (so scenarios don't see each other's data)
/// and the ids returned on creation.
/// </summary>
public sealed class TaskRegistry
{
    private readonly string _suffix = Guid.NewGuid().ToString("N")[..8];
    private readonly Dictionary<string, Guid> _idsByName = new();

    public string UniqueName(string name) => $"{name} [{_suffix}]";

    public void Register(string name, Guid id) => _idsByName[name] = id;

    public Guid GetId(string name) => _idsByName[name];

    public IReadOnlyCollection<Guid> Ids => _idsByName.Values;
}
