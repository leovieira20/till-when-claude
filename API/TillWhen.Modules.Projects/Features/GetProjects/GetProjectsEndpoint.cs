using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Projects.Features.GetProjects;

[HttpGet("/projects")]
[AllowAnonymous]
public sealed class GetProjectsEndpoint : EndpointWithoutRequest<Results<Ok<GetProjectsResult>, ProblemHttpResult>>
{
    public override async Task<Results<Ok<GetProjectsResult>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await new GetProjectsQuery().ExecuteAsync(ct);

        return result.Match<Results<Ok<GetProjectsResult>, ProblemHttpResult>>(
            success => TypedResults.Ok(success.Value),
            failure => failure.Error.Match<Results<Ok<GetProjectsResult>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
