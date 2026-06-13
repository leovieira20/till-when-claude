using FastEndpoints;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetAllowanceSettings;

public sealed record GetAllowanceSettingsQuery : ICommand<Result<AllowanceSettingsResult, GetAllowanceSettingsError>>;

public sealed record AllowanceSettingsResult(double DailyAllowanceLimitHours);
