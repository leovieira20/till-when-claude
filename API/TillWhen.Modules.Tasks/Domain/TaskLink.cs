namespace TillWhen.Modules.Tasks.Domain;

public sealed record TaskLink(Guid TaskId, TaskLinkType LinkType);

public static class TaskLinkTypeExtensions
{
    public static TaskLinkType Invert(this TaskLinkType linkType) => linkType switch
    {
        TaskLinkType.Predecessor => TaskLinkType.Successor,
        TaskLinkType.Successor => TaskLinkType.Predecessor,
        _ => throw new ArgumentOutOfRangeException(nameof(linkType), linkType, null),
    };
}
