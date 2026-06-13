using FastEndpoints;
using FluentValidation;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

public sealed class CreateTaskValidator : Validator<CreateTaskRequest>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.EstimateHours).GreaterThan(0);
        RuleFor(x => x.AllowanceHours).GreaterThan(0);
        RuleFor(x => x.Priority).GreaterThanOrEqualTo(0);
    }
}
