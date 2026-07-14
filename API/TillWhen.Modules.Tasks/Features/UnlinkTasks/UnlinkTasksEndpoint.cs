using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.UnlinkTasks;

public sealed class UnlinkTasksEndpoint : EndpointWithoutRequest<Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/tasks/{id}/links/{linkedTaskId}");
        AllowAnonymous();
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var taskId = Route<Guid>("id");
        var linkedTaskId = Route<Guid>("linkedTaskId");

        var command = new UnlinkTasksCommand(taskId, linkedTaskId);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
            success => TypedResults.NoContent(),
            failure => failure.Error.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
