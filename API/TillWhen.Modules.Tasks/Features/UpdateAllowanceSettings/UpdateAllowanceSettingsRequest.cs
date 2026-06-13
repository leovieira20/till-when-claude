namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

public sealed class UpdateAllowanceSettingsRequest
{
    public double DailyAllowanceLimitHours { get; init; } = 8;
}

public sealed record UpdateAllowanceSettingsResponse(double DailyAllowanceLimitHours);
