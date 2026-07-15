using TillWhen.Modules.Tasks.Domain;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

public sealed class LinkTasksRequest
{
    public Guid Id { get; init; }

    public Guid LinkedTaskId { get; init; }

    public TaskLinkType LinkType { get; init; }
}
