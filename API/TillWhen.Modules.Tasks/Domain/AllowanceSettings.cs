using System.Text.Json.Serialization;

namespace TillWhen.Modules.Tasks.Domain;

/// <summary>
/// Singleton document holding the configurable limit on how many allowance hours the
/// <see cref="Features.TaskAllowanceQueue.TaskAllowanceQueueSubscription"/> read model schedules
/// per day before spilling remaining tasks over to the next day.
/// </summary>
public sealed class AllowanceSettings
{
    public static readonly Guid SingletonId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public const double DefaultDailyAllowanceLimitHours = 8;

    [JsonInclude]
    public Guid Id { get; private set; }

    [JsonInclude]
    public double DailyAllowanceLimitHours { get; private set; }

    public static AllowanceSettings CreateDefault() => new()
    {
        Id = SingletonId,
        DailyAllowanceLimitHours = DefaultDailyAllowanceLimitHours,
    };

    public static AllowanceSettings Create(double dailyAllowanceLimitHours) => new()
    {
        Id = SingletonId,
        DailyAllowanceLimitHours = dailyAllowanceLimitHours,
    };
}
