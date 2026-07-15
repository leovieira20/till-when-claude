using System.Net;
using System.Net.Http.Json;
using Reqnroll;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.Modules.Tasks.Features.LinkTasks;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

[Binding]
public sealed class LinkTasksSteps(ApiClientContext api, TaskRegistry tasks, EventStoreContext eventStore)
{
    [When(@"I link ""(.*)"" to ""(.*)"" as an? (Predecessor|Successor)")]
    public async Task WhenILinkATaskToAnother(string name, string linkedName, TaskLinkType linkType)
    {
        await LinkTasks(name, linkedName, linkType);
    }

    [Given(@"""(.*)"" has already been linked to ""(.*)"" as an? (Predecessor|Successor)")]
    public async Task GivenTheTasksHaveAlreadyBeenLinked(string name, string linkedName, TaskLinkType linkType)
    {
        var response = await LinkTasks(name, linkedName, linkType);
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
    }

    [Then("the link is created successfully")]
    public async Task ThenTheLinkIsCreatedSuccessfully()
    {
        await Assert.That(api.LastResponse!.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
    }

    [Then(@"a TaskLinked event is persisted for the task ""(.*)"" linking to ""(.*)"" as an? (Predecessor|Successor)")]
    public async Task ThenATaskLinkedEventIsPersisted(string name, string linkedName, TaskLinkType linkType)
    {
        var events = await eventStore.FetchEventsAsync(tasks.GetId(name));
        var linkedTaskId = tasks.GetId(linkedName);

        var taskLinked = events.OfType<TaskLinked>().SingleOrDefault(e => e.LinkedTaskId == linkedTaskId);

        await Assert.That(taskLinked).IsNotNull();
        await Assert.That(taskLinked!.LinkType).IsEqualTo(linkType);
    }

    [Then(@"only one TaskLinked event is persisted for the task ""(.*)"" linking to ""(.*)""")]
    public async Task ThenOnlyOneTaskLinkedEventIsPersisted(string name, string linkedName)
    {
        var events = await eventStore.FetchEventsAsync(tasks.GetId(name));
        var linkedTaskId = tasks.GetId(linkedName);

        await Assert.That(events.OfType<TaskLinked>().Count(e => e.LinkedTaskId == linkedTaskId)).IsEqualTo(1);
    }

    private async Task<HttpResponseMessage> LinkTasks(string name, string linkedName, TaskLinkType linkType)
    {
        var response = await api.Client.PostAsJsonAsync($"/tasks/{tasks.GetId(name)}/links", new LinkTasksRequest
        {
            Id = tasks.GetId(name),
            LinkedTaskId = tasks.GetId(linkedName),
            LinkType = linkType,
        });
        api.LastResponse = response;

        return response;
    }
}
