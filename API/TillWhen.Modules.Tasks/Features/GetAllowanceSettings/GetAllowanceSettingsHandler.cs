using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetAllowanceSettings;

public sealed class GetAllowanceSettingsHandler(IQuerySession session)
    : ICommandHandler<GetAllowanceSettingsQuery, Result<AllowanceSettingsResult, GetAllowanceSettingsError>>
{
    public async Task<Result<AllowanceSettingsResult, GetAllowanceSettingsError>> ExecuteAsync(GetAllowanceSettingsQuery command, CancellationToken ct)
    {
        try
        {
            var settings = await session.LoadAsync<AllowanceSettings>(AllowanceSettings.SingletonId, ct);
            var dailyAllowanceLimitHours = settings?.DailyAllowanceLimitHours ?? AllowanceSettings.DefaultDailyAllowanceLimitHours;

            return new AllowanceSettingsResult(dailyAllowanceLimitHours);
        }
        catch (Exception ex)
        {
            GetAllowanceSettingsError error = new GetAllowanceSettingsError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }
    }
}
