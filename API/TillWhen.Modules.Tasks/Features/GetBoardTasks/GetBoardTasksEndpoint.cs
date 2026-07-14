using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.GetBoardTasks;

[HttpGet("/tasks")]
[AllowAnonymous]
public sealed class GetBoardTasksEndpoint : EndpointWithoutRequest<Results<Ok<GetBoardTasksResult>, ProblemHttpResult>>
{
    public override async Task<Results<Ok<GetBoardTasksResult>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await new GetBoardTasksQuery().ExecuteAsync(ct);

        return result.Match<Results<Ok<GetBoardTasksResult>, ProblemHttpResult>>(
            success => TypedResults.Ok(success.Value),
            failure => failure.Error.Match<Results<Ok<GetBoardTasksResult>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
