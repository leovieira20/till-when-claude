using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

[HttpPost("/tasks/{id}/links")]
[AllowAnonymous]
public sealed class LinkTasksEndpoint : Endpoint<LinkTasksRequest, Results<NoContent, NotFound, BadRequest, ProblemHttpResult>>
{
    public override async Task<Results<NoContent, NotFound, BadRequest, ProblemHttpResult>> ExecuteAsync(LinkTasksRequest req, CancellationToken ct)
    {
        var command = new LinkTasksCommand(req.Id, req.LinkedTaskId, req.LinkType);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<NoContent, NotFound, BadRequest, ProblemHttpResult>>(
            success => TypedResults.NoContent(),
            failure => failure.Error.Match<Results<NoContent, NotFound, BadRequest, ProblemHttpResult>>(
                sameTask => TypedResults.BadRequest(),
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
