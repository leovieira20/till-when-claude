using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

public sealed record UpdateAllowanceSettingsCommand(double DailyAllowanceLimitHours)
    : ICommand<Result<UpdateAllowanceSettingsResult, UpdateAllowanceSettingsError>>;

public sealed record UpdateAllowanceSettingsResult(double DailyAllowanceLimitHours);
