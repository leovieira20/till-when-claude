using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetTaskDetails;

[Union]
public partial record GetTaskDetailsError
{
    partial record TaskNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
