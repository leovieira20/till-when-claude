using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CompleteTask;

[Union]
public partial record CompleteTaskError
{
    partial record TaskNotFound;

    partial record TaskAlreadyDone;

    partial record Infrastructure(InfrastructureError Error);
}
