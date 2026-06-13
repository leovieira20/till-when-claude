using FastEndpoints;
using FluentValidation;

namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

public sealed class UpdateAllowanceSettingsValidator : Validator<UpdateAllowanceSettingsRequest>
{
    public UpdateAllowanceSettingsValidator()
    {
        RuleFor(x => x.DailyAllowanceLimitHours).GreaterThan(0);
    }
}
