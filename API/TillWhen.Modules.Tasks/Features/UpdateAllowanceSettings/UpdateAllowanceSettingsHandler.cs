using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

public sealed class UpdateAllowanceSettingsHandler(IDocumentSession session)
    : ICommandHandler<UpdateAllowanceSettingsCommand, Result<UpdateAllowanceSettingsResult, UpdateAllowanceSettingsError>>
{
    public async Task<Result<UpdateAllowanceSettingsResult, UpdateAllowanceSettingsError>> ExecuteAsync(UpdateAllowanceSettingsCommand command, CancellationToken ct)
    {
        try
        {
            session.Store(AllowanceSettings.Create(command.DailyAllowanceLimitHours));
            await session.SaveChangesAsync(ct);

            return new UpdateAllowanceSettingsResult(command.DailyAllowanceLimitHours);
        }
        catch (Exception ex)
        {
            UpdateAllowanceSettingsError error = new UpdateAllowanceSettingsError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }
    }
}
