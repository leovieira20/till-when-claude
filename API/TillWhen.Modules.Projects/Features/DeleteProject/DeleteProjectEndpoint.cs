using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Projects.Features.DeleteProject;

public sealed class DeleteProjectEndpoint : EndpointWithoutRequest<Results<NoContent, NotFound, ProblemHttpResult>>
{
    public override void Configure()
    {
        Delete("/projects/{id}");
        AllowAnonymous();
    }

    public override async Task<Results<NoContent, NotFound, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var projectId = Route<Guid>("id");

        var command = new DeleteProjectCommand(projectId);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
            success => TypedResults.NoContent(),
            failure => failure.Error.Match<Results<NoContent, NotFound, ProblemHttpResult>>(
                notFound => TypedResults.NotFound(),
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
