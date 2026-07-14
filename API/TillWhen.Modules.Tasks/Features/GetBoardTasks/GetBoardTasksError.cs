using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetBoardTasks;

[Union]
public partial record GetBoardTasksError
{
    partial record Infrastructure(InfrastructureError Error);
}
