using FastEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

[HttpPut("/allowance-settings")]
[AllowAnonymous]
public sealed class UpdateAllowanceSettingsEndpoint : Endpoint<UpdateAllowanceSettingsRequest, Results<Ok<UpdateAllowanceSettingsResponse>, ProblemHttpResult>>
{
    public override async Task<Results<Ok<UpdateAllowanceSettingsResponse>, ProblemHttpResult>> ExecuteAsync(UpdateAllowanceSettingsRequest req, CancellationToken ct)
    {
        var command = new UpdateAllowanceSettingsCommand(req.DailyAllowanceLimitHours);
        var result = await command.ExecuteAsync(ct);

        return result.Match<Results<Ok<UpdateAllowanceSettingsResponse>, ProblemHttpResult>>(
            success => TypedResults.Ok(new UpdateAllowanceSettingsResponse(success.Value.DailyAllowanceLimitHours)),
            failure => failure.Error.Match<Results<Ok<UpdateAllowanceSettingsResponse>, ProblemHttpResult>>(
                infrastructure => TypedResults.Problem(detail: infrastructure.Error.Message, statusCode: StatusCodes.Status500InternalServerError)));
    }
}
