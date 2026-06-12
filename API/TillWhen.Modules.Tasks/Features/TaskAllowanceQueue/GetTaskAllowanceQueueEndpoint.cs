using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

[HttpGet("/task-allowance-queue")]
[AllowAnonymous]
public sealed class GetTaskAllowanceQueueEndpoint : EndpointWithoutRequest<Results<Ok<TaskAllowanceQueueResult>, ProblemHttpResult>>
{
    public override async Task<Results<Ok<TaskAllowanceQueueResult>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await new GetTaskAllowanceQueueQuery().ExecuteAsync(ct);

        return result.Match<Results<Ok<TaskAllowanceQueueResult>, ProblemHttpResult>>(
            success => TypedResults.Ok(success.Value),
            failure => failure.Error.Match<Results<Ok<TaskAllowanceQueueResult>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
