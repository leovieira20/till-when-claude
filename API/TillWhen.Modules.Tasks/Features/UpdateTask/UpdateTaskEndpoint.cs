using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.UpdateTask;

[HttpPut("/tasks/{id}")]
[AllowAnonymous]
public sealed class UpdateTaskEndpoint : Endpoint<UpdateTaskRequest, Results<Ok<UpdateTaskResponse>, NotFound, ProblemHttpResult>>
{
    public override async Task<Results<Ok<UpdateTaskResponse>, NotFound, ProblemHttpResult>> ExecuteAsync(UpdateTaskRequest req, CancellationToken ct)
    {
        var command = new UpdateTaskCommand(req.Id, req.Name, req.EstimateHours, req.AllowanceHours, req.Priority);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Ok<UpdateTaskResponse>, NotFound, ProblemHttpResult>>(
            success => TypedResults.Ok(new UpdateTaskResponse(success.Value.TaskId, success.Value.Name, success.Value.EstimateHours, success.Value.AllowanceHours, success.Value.Priority)),
            failure => failure.Error.Match<Results<Ok<UpdateTaskResponse>, NotFound, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
