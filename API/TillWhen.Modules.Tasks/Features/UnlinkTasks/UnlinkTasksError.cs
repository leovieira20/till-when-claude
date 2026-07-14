using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UnlinkTasks;

[Union]
public partial record UnlinkTasksError
{
    partial record TaskNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
