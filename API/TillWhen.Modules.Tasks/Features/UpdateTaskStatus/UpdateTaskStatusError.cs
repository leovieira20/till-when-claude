using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateTaskStatus;

[Union]
public partial record UpdateTaskStatusError
{
    partial record TaskNotFound;

    partial record TaskAlreadyDone;

    partial record Infrastructure(InfrastructureError Error);
}
