namespace TillWhen.Modules.Tasks.Features.UnlinkTasks;

public sealed class UnlinkTasksRequest
{
    public Guid Id { get; init; }

    public Guid LinkedTaskId { get; init; }
}
