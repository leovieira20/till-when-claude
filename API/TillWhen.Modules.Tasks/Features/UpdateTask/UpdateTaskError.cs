using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTask;

[Union]
public partial record UpdateTaskError
{
    partial record TaskNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
