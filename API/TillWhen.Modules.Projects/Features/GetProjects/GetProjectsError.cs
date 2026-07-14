using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.GetProjects;

[Union]
public partial record GetProjectsError
{
    partial record Infrastructure(InfrastructureError Error);
}
