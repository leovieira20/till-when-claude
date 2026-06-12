using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.TaskAllowanceQueue;

[Union]
public partial record GetTaskAllowanceQueueError
{
    partial record Infrastructure(InfrastructureError Error);
}
