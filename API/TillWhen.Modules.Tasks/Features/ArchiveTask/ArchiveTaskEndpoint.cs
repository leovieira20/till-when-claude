using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.ArchiveTask;

public sealed class ArchiveTaskEndpoint : Endpoint<ArchiveTaskRequest, Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/tasks/{id}/archive");
        AllowAnonymous();

        // This endpoint takes its only input from the route, so requests are sent without a
        // body or Content-Type header. Without this, FastEndpoints' default "accepts"
        // metadata requires application/json and the request is rejected with 415.
        Options(x => x.Accepts<ArchiveTaskRequest>());
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>> ExecuteAsync(ArchiveTaskRequest req, CancellationToken ct)
    {
        var command = new ArchiveTaskCommand(req.Id);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
            success => TypedResults.NoContent(),
            failure => failure.Error.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
