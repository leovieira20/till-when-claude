using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.CompleteTask;

public sealed class CompleteTaskEndpoint : Endpoint<CompleteTaskRequest, Results<NoContent, NotFound, Conflict, ProblemHttpResult>>
{
    public override void Configure()
    {
        Post("/tasks/{id}/complete");
        AllowAnonymous();

        // This endpoint takes its only input from the route, so requests are sent without a
        // body or Content-Type header. Without this, FastEndpoints' default "accepts"
        // metadata requires application/json and the request is rejected with 415.
        Options(x => x.Accepts<CompleteTaskRequest>());
    }

    public override async Task<Results<NoContent, NotFound, Conflict, ProblemHttpResult>> ExecuteAsync(CompleteTaskRequest req, CancellationToken ct)
    {
        var command = new CompleteTaskCommand(req.Id);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<NoContent, NotFound, Conflict, ProblemHttpResult>>(
            success => TypedResults.NoContent(),
            failure => failure.Error.Match<Results<NoContent, NotFound, Conflict, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                alreadyDone => TypedResults.Conflict(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
