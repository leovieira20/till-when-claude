using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

[Union]
public partial record CreateTaskError
{
    partial record Infrastructure(InfrastructureError Error);
}
