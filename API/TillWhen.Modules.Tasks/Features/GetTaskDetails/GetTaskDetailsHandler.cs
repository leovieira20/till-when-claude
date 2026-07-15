using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetTaskDetails;

public sealed class GetTaskDetailsHandler(IQuerySession session)
    : ICommandHandler<GetTaskDetailsCommand, Result<GetTaskDetailsResult, GetTaskDetailsError>>
{
    public async Task<Result<GetTaskDetailsResult, GetTaskDetailsError>> ExecuteAsync(GetTaskDetailsCommand command, CancellationToken ct)
    {
        TaskAggregate? task;

        try
        {
            task = await session.LoadAsync<TaskAggregate>(command.TaskId, ct);
        }
        catch (Exception ex)
        {
            return new GetTaskDetailsError.Infrastructure(new InfrastructureError(ex.Message));
        }

        if (task is null)
        {
            return new GetTaskDetailsError.TaskNotFound();
        }

        IReadOnlyList<TaskLinkDetail> links;

        try
        {
            var linkedTaskIds = task.Links.Select(l => l.TaskId).ToArray();
            var linkedTasks = await session.Query<TaskAggregate>()
                .Where(t => linkedTaskIds.Contains(t.Id))
                .ToListAsync(token: ct);
            var linkedTasksById = linkedTasks.ToDictionary(t => t.Id);

            links = task.Links
                .Where(l => linkedTasksById.ContainsKey(l.TaskId))
                .Select(l => new TaskLinkDetail(l.TaskId, linkedTasksById[l.TaskId].Name, l.LinkType))
                .ToList();
        }
        catch (Exception ex)
        {
            return new GetTaskDetailsError.Infrastructure(new InfrastructureError(ex.Message));
        }

        return new GetTaskDetailsResult(task.Id, task.Name, task.EstimateHours, task.AllowanceHours, task.Priority, links);
    }
}
