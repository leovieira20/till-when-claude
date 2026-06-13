using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.GetAllowanceSettings;

[HttpGet("/allowance-settings")]
[AllowAnonymous]
public sealed class GetAllowanceSettingsEndpoint : EndpointWithoutRequest<Results<Ok<AllowanceSettingsResult>, ProblemHttpResult>>
{
    public override async Task<Results<Ok<AllowanceSettingsResult>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await new GetAllowanceSettingsQuery().ExecuteAsync(ct);

        return result.Match<Results<Ok<AllowanceSettingsResult>, ProblemHttpResult>>(
            success => TypedResults.Ok(success.Value),
            failure => failure.Error.Match<Results<Ok<AllowanceSettingsResult>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
