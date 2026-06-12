using System.Net;
using Reqnroll;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

[Binding]
public sealed class CompleteTaskSteps(ApiClientContext api, TaskRegistry tasks, EventStoreContext eventStore)
{
    [When(@"I complete the task ""(.*)""")]
    public async Task WhenICompleteTheTask(string name)
    {
        api.LastResponse = await api.Client.PostAsync($"/tasks/{tasks.GetId(name)}/complete", content: null);
    }

    [When("I complete a task with an unknown id")]
    public async Task WhenICompleteATaskWithAnUnknownId()
    {
        api.LastResponse = await api.Client.PostAsync($"/tasks/{Guid.NewGuid()}/complete", content: null);
    }

    [Given(@"the task ""(.*)"" has already been completed")]
    public async Task GivenTheTaskHasAlreadyBeenCompleted(string name)
    {
        var response = await api.Client.PostAsync($"/tasks/{tasks.GetId(name)}/complete", content: null);
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
    }

    [Then("completing the task succeeds")]
    public async Task ThenCompletingTheTaskSucceeds()
    {
        await Assert.That(api.LastResponse!.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
    }

    [Then("completing the task fails with not found")]
    public async Task ThenCompletingTheTaskFailsWithNotFound()
    {
        await Assert.That(api.LastResponse!.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Then("completing the task fails with conflict")]
    public async Task ThenCompletingTheTaskFailsWithConflict()
    {
        await Assert.That(api.LastResponse!.StatusCode).IsEqualTo(HttpStatusCode.Conflict);
    }

    [Then(@"a TaskCompleted event is persisted for the task ""(.*)""")]
    public async Task ThenATaskCompletedEventIsPersisted(string name)
    {
        var events = await eventStore.FetchEventsAsync(tasks.GetId(name));

        await Assert.That(events.OfType<TaskCompleted>()).HasSingleItem();
    }
}
