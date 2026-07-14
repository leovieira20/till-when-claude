using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Projects.Features.CreateProject;

[HttpPost("/projects")]
[AllowAnonymous]
public sealed class CreateProjectEndpoint : Endpoint<CreateProjectRequest, Results<Created<CreateProjectResponse>, ProblemHttpResult>>
{
    public override async Task<Results<Created<CreateProjectResponse>, ProblemHttpResult>> ExecuteAsync(CreateProjectRequest req, CancellationToken ct)
    {
        var command = new CreateProjectCommand(req.Name);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Created<CreateProjectResponse>, ProblemHttpResult>>(
            success => TypedResults.Created($"/projects/{success.Value.ProjectId}", new CreateProjectResponse(success.Value.ProjectId, success.Value.Name, success.Value.CreatedAt)),
            failure => failure.Error.Match<Results<Created<CreateProjectResponse>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
