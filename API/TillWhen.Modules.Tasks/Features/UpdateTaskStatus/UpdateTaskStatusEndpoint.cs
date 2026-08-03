using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

[HttpPut("/tasks/{id}/status")]
[AllowAnonymous]
public sealed class UpdateTaskStatusEndpoint : Endpoint<UpdateTaskStatusRequest, Results<Ok<UpdateTaskStatusResponse>, NotFound, Conflict, ProblemHttpResult>>
{
    public override async Task<Results<Ok<UpdateTaskStatusResponse>, NotFound, Conflict, ProblemHttpResult>> ExecuteAsync(UpdateTaskStatusRequest req, CancellationToken ct)
    {
        var command = new UpdateTaskStatusCommand(req.Id, req.Status, req.BlockedReason);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Ok<UpdateTaskStatusResponse>, NotFound, Conflict, ProblemHttpResult>>(
            success => TypedResults.Ok(new UpdateTaskStatusResponse(success.Value.TaskId, success.Value.Status, success.Value.BlockedReason)),
            failure => failure.Error.Match<Results<Ok<UpdateTaskStatusResponse>, NotFound, Conflict, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                alreadyDone => TypedResults.Conflict(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
