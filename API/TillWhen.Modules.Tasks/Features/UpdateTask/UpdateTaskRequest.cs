namespace TillWhen.Modules.Tasks.Features.UpdateTask;

public sealed class UpdateTaskRequest
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public double EstimateHours { get; init; } = 8;

    public double AllowanceHours { get; init; } = 8;

    public int Priority { get; init; }
}

public sealed record UpdateTaskResponse(Guid TaskId, string Name, double EstimateHours, double AllowanceHours, int Priority);
