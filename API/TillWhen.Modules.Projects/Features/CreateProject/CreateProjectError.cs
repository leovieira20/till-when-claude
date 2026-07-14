using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.CreateProject;

[Union]
public partial record CreateProjectError
{
    partial record Infrastructure(InfrastructureError Error);
}
