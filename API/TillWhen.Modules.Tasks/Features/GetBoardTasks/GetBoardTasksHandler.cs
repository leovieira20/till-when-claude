using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetBoardTasks;

public sealed class GetBoardTasksHandler(IQuerySession session)
    : ICommandHandler<GetBoardTasksQuery, Result<GetBoardTasksResult, GetBoardTasksError>>
{
    public async Task<Result<GetBoardTasksResult, GetBoardTasksError>> ExecuteAsync(GetBoardTasksQuery command, CancellationToken ct)
    {
        IReadOnlyList<TaskAggregate> tasks;

        try
        {
            tasks = await session.Query<TaskAggregate>().ToListAsync(token: ct);
        }
        catch (Exception ex)
        {
            GetBoardTasksError error = new GetBoardTasksError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        var boardTasks = tasks
            .Where(t => t.ProjectId is not null && !t.Archived && t.Status != TaskItemStatus.Done && t.Status != TaskItemStatus.Cancelled)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Select(t => new BoardTaskSummary(t.Id, t.Name, t.ProjectId!.Value, t.Status, t.Priority, t.Links, t.BlockedReason))
            .ToList();

        return new GetBoardTasksResult(boardTasks);
    }
}
