using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Projects.Features.DeleteProject;

[Union]
public partial record DeleteProjectError
{
    partial record ProjectNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
