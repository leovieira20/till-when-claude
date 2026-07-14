using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

[HttpPost("/tasks")]
[AllowAnonymous]
public sealed class CreateTaskEndpoint : Endpoint<CreateTaskRequest, Results<Created<CreateTaskResponse>, ProblemHttpResult>>
{
    public override async Task<Results<Created<CreateTaskResponse>, ProblemHttpResult>> ExecuteAsync(CreateTaskRequest req, CancellationToken ct)
    {
        var command = new CreateTaskCommand(req.Name, req.EstimateHours, req.AllowanceHours, req.Priority, req.ProjectId, req.Status);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Created<CreateTaskResponse>, ProblemHttpResult>>(
            success => TypedResults.Created($"/tasks/{success.Value.TaskId}", new CreateTaskResponse(success.Value.TaskId)),
            failure => failure.Error.Match<Results<Created<CreateTaskResponse>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
