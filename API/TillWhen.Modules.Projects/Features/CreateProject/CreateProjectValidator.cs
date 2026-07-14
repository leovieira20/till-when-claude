using FastEndpoints;
using FluentValidation;

namespace TillWhen.Modules.Projects.Features.CreateProject;

public sealed class CreateProjectValidator : Validator<CreateProjectRequest>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
    }
}
