using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.GetTaskDetails;

public sealed record GetTaskDetailsResponse(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority,
    IReadOnlyList<TaskLinkDetail> Links);

[HttpGet("/tasks/{id}")]
[AllowAnonymous]
public sealed class GetTaskDetailsEndpoint : Endpoint<GetTaskDetailsRequest, Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>>
{
    public override async Task<Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>> ExecuteAsync(GetTaskDetailsRequest req, CancellationToken ct)
    {
        var command = new GetTaskDetailsCommand(req.Id);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>>(
            success => TypedResults.Ok(new GetTaskDetailsResponse(
                success.Value.TaskId,
                success.Value.Name,
                success.Value.EstimateHours,
                success.Value.AllowanceHours,
                success.Value.Priority,
                success.Value.Links)),
            failure => failure.Error.Match<Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
