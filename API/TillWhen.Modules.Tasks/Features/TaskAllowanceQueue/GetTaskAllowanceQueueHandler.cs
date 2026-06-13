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

        // Remaining capacity and scheduled items per day, indexed from today (0 = today).
        var dayCapacities = new List<double>();
        var dayItems = new List<List<TaskAllowanceQueueItem>>();

        void EnsureDay(int day)
        {
            while (dayCapacities.Count <= day)
            {
                dayCapacities.Add(dailyAllowanceLimitHours);
                dayItems.Add([]);
            }
        }

        foreach (var task in ordered)
        {
            var remainingEstimateHours = task.EstimateHours;

            // A task can only receive one allowance entry per day, so its next chunk (if
            // any) must land on a later day than its previous chunk - even if the current
            // day still has spare capacity for other tasks.
            var nextAllowedDay = 0;

            while (remainingEstimateHours > 0)
            {
                var day = nextAllowedDay;
                EnsureDay(day);

                while (dayCapacities[day] <= 0)
                {
                    day++;
                    EnsureDay(day);
                }

                var allowanceForDay = Math.Min(Math.Min(task.AllowanceHours, remainingEstimateHours), dayCapacities[day]);

                dayItems[day].Add(new TaskAllowanceQueueItem(task.Id, task.Name, task.EstimateHours, allowanceForDay, task.Priority));

                dayCapacities[day] -= allowanceForDay;
                remainingEstimateHours -= allowanceForDay;
                nextAllowedDay = day + 1;
            }
        }

        var groups = dayItems
            .Select((items, index) => new TaskAllowanceQueueGroup(today.AddDays(index), items))
            .ToList();

        return new TaskAllowanceQueueResult(groups);
    }
}
