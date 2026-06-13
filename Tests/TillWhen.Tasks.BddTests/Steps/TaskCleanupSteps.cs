using Reqnroll;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

/// <summary>
/// Completes every task created during a scenario once it ends, so leftover pending tasks
/// don't linger in the (global, shared) Task Allowance Queue read model and skew the day
/// grouping seen by later scenarios.
/// </summary>
[Binding]
public sealed class TaskCleanupSteps(ApiClientContext api, TaskRegistry tasks)
{
    [AfterScenario]
    public async Task CompleteTasksCreatedDuringScenario()
    {
        foreach (var id in tasks.Ids)
        {
            await api.Client.PostAsync($"/tasks/{id}/complete", content: null);
        }
    }
}
