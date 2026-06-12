using System.Net.Http.Json;
using Marten.Events;
using Reqnroll;
using TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

[Binding]
public sealed class TaskAllowanceQueueSteps(ApiClientContext api, TaskRegistry tasks)
{
    private TaskAllowanceQueueResult? _queue;

    [When("I view the task allowance queue")]
    public async Task WhenIViewTheTaskAllowanceQueue()
    {
        _queue = await FetchQueueAsync();
    }

    [Then(@"the task allowance queue does not contain a task named ""(.*)""")]
    public async Task ThenTheQueueDoesNotContainATask(string name)
    {
        var queue = _queue ?? await FetchQueueAsync();
        var uniqueName = tasks.UniqueName(name);

        var containsTask = queue.Groups
            .SelectMany(g => g.Tasks)
            .Any(t => t.Name == uniqueName);

        await Assert.That(containsTask).IsFalse();
    }

    [Then("the queue contains a group for today with the following tasks")]
    public async Task ThenTheQueueContainsAGroupForTodayWithTheFollowingTasks(DataTable table)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var group = _queue!.Groups.FirstOrDefault(g => g.Date == today);

        await Assert.That(group).IsNotNull();

        foreach (var row in table.Rows)
        {
            var uniqueName = tasks.UniqueName(row["Name"]);
            var item = group!.Tasks.FirstOrDefault(t => t.Name == uniqueName);

            await Assert.That(item).IsNotNull();
            await Assert.That(item!.EstimateHours).IsEqualTo(double.Parse(row["EstimateHours"]));
            await Assert.That(item.AllowanceHours).IsEqualTo(double.Parse(row["AllowanceHours"]));
        }
    }

    private async Task<TaskAllowanceQueueResult> FetchQueueAsync()
    {
        // The Task Allowance Queue read model is maintained by an async subscription, so wait
        // for the daemon to catch up before querying to avoid flaky, eventually-consistent reads.
        await TestRunHooks.Factory.Services.ForceAllMartenDaemonActivityToCatchUpAsync(CancellationToken.None);

        var response = await api.Client.GetAsync("/task-allowance-queue");
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<TaskAllowanceQueueResult>())!;
    }
}
