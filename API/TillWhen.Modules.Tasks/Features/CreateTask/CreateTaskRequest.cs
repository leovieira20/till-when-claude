namespace TillWhen.Modules.Tasks.Features.CreateTask;

public sealed class CreateTaskRequest
{
    public string Name { get; init; } = string.Empty;

    public double EstimateHours { get; init; } = 8;

    public double AllowanceHours { get; init; } = 8;

    public int Priority { get; init; }
}

public sealed record CreateTaskResponse(Guid TaskId);
