using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

public sealed class GetTaskAllowanceQueueHandler(IQuerySession session)
    : ICommandHandler<GetTaskAllowanceQueueQuery, Result<TaskAllowanceQueueResult, GetTaskAllowanceQueueError>>
{
    public async Task<Result<TaskAllowanceQueueResult, GetTaskAllowanceQueueError>> ExecuteAsync(GetTaskAllowanceQueueQuery command, CancellationToken ct)
    {
        IReadOnlyList<TaskAllowanceQueueEntry> pendingTasks;

        try
        {
            pendingTasks = await session.Query<TaskAllowanceQueueEntry>().ToListAsync(token: ct);
        }
        catch (Exception ex)
        {
            GetTaskAllowanceQueueError error = new GetTaskAllowanceQueueError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        var groups = pendingTasks
            .GroupBy(t => DateOnly.FromDateTime(t.CreatedAt.UtcDateTime))
            .OrderBy(g => g.Key)
            .Select(g => new TaskAllowanceQueueGroup(
                g.Key,
                g.OrderBy(t => t.CreatedAt)
                    .Select(t => new TaskAllowanceQueueItem(t.Id, t.Name, t.EstimateHours, t.AllowanceHours))
                    .ToList()))
            .ToList();

        return new TaskAllowanceQueueResult(groups);
    }
}
