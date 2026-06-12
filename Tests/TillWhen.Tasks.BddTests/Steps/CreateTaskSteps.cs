using System.Net;
using System.Net.Http.Json;
using Reqnroll;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.Modules.Tasks.Features.CreateTask;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

[Binding]
public sealed class CreateTaskSteps(ApiClientContext api, TaskRegistry tasks, EventStoreContext eventStore)
{
    [When(@"I create a task named ""(.*)"" with an estimate of (.*) hours and an allowance of (.*) hours")]
    public async Task WhenICreateATaskWithEstimateAndAllowance(string name, double estimateHours, double allowanceHours)
    {
        await CreateTask(name, new CreateTaskRequest
        {
            Name = tasks.UniqueName(name),
            EstimateHours = estimateHours,
            AllowanceHours = allowanceHours,
        });
    }

    [When(@"I create a task named ""(.*)"" with the default estimate and allowance")]
    public async Task WhenICreateATaskWithDefaults(string name)
    {
        await CreateTask(name, new CreateTaskRequest
        {
            Name = tasks.UniqueName(name),
        });
    }

    [Given(@"a task named ""(.*)"" exists with an estimate of (.*) hours and an allowance of (.*) hours")]
    public async Task GivenATaskExists(string name, double estimateHours, double allowanceHours)
    {
        await CreateTask(name, new CreateTaskRequest
        {
            Name = tasks.UniqueName(name),
            EstimateHours = estimateHours,
            AllowanceHours = allowanceHours,
        });
    }

    [Given("the following tasks have been created today")]
    public async Task GivenTheFollowingTasksHaveBeenCreatedToday(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            var name = row["Name"];

            await CreateTask(name, new CreateTaskRequest
            {
                Name = tasks.UniqueName(name),
                EstimateHours = double.Parse(row["EstimateHours"]),
                AllowanceHours = double.Parse(row["AllowanceHours"]),
            });
        }
    }

    [Then("the task is created successfully")]
    public async Task ThenTheTaskIsCreatedSuccessfully()
    {
        await Assert.That(api.LastResponse!.StatusCode).IsEqualTo(HttpStatusCode.Created);
    }

    [Then(@"a TaskCreated event is persisted for the task ""(.*)"" with an estimate of (.*) hours and an allowance of (.*) hours")]
    public async Task ThenATaskCreatedEventIsPersisted(string name, double estimateHours, double allowanceHours)
    {
        var events = await eventStore.FetchEventsAsync(tasks.GetId(name));

        var taskCreated = events.OfType<TaskCreated>().SingleOrDefault();

        await Assert.That(taskCreated).IsNotNull();
        await Assert.That(taskCreated!.Name).IsEqualTo(tasks.UniqueName(name));
        await Assert.That(taskCreated.EstimateHours).IsEqualTo(estimateHours);
        await Assert.That(taskCreated.AllowanceHours).IsEqualTo(allowanceHours);
    }

    private async Task CreateTask(string logicalName, CreateTaskRequest request)
    {
        var response = await api.Client.PostAsJsonAsync("/tasks", request);
        api.LastResponse = response;

        if (response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadFromJsonAsync<CreateTaskResponse>();
            tasks.Register(logicalName, body!.TaskId);
        }
    }
}
