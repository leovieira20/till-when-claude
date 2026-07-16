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

public sealed class GetTaskDetailsEndpoint : EndpointWithoutRequest<Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Get("/tasks/{id}");
        AllowAnonymous();
    }

    public override async Task<Results<Ok<GetTaskDetailsResponse>, NotFound, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");

        var command = new GetTaskDetailsCommand(id);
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
