using FastEndpoints;
using FluentValidation;

namespace TillWhen.Modules.Tasks.Features.UpdateTask;

public sealed class UpdateTaskValidator : Validator<UpdateTaskRequest>
{
    public UpdateTaskValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.EstimateHours).GreaterThan(0);
        RuleFor(x => x.AllowanceHours).GreaterThan(0);
        RuleFor(x => x.Priority).GreaterThanOrEqualTo(0);
    }
}
