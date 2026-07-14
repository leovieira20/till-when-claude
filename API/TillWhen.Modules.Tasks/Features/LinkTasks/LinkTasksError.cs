using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.LinkTasks;

[Union]
public partial record LinkTasksError
{
    partial record SameTask;

    partial record TaskNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
