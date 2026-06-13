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
        AllowanceSettings? settings;

        try
        {
            pendingTasks = await session.Query<TaskAllowanceQueueEntry>().ToListAsync(token: ct);
            settings = await session.LoadAsync<AllowanceSettings>(AllowanceSettings.SingletonId, ct);
        }
        catch (Exception ex)
        {
            GetTaskAllowanceQueueError error = new GetTaskAllowanceQueueError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        var dailyAllowanceLimitHours = settings?.DailyAllowanceLimitHours ?? AllowanceSettings.DefaultDailyAllowanceLimitHours;

        var ordered = pendingTasks
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToList();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var groups = new List<TaskAllowanceQueueGroup>();

        var currentDate = today;
        var currentDayHours = 0.0;
        var currentDayTasks = new List<TaskAllowanceQueueItem>();

        foreach (var task in ordered)
        {
            if (currentDayHours > 0 && currentDayHours + task.AllowanceHours > dailyAllowanceLimitHours)
            {
                groups.Add(new TaskAllowanceQueueGroup(currentDate, currentDayTasks));
                currentDate = currentDate.AddDays(1);
                currentDayHours = 0;
                currentDayTasks = [];
            }

            currentDayTasks.Add(new TaskAllowanceQueueItem(task.Id, task.Name, task.EstimateHours, task.AllowanceHours, task.Priority));
            currentDayHours += task.AllowanceHours;
        }

        if (currentDayTasks.Count > 0)
        {
            groups.Add(new TaskAllowanceQueueGroup(currentDate, currentDayTasks));
        }

        return new TaskAllowanceQueueResult(groups);
    }
}
