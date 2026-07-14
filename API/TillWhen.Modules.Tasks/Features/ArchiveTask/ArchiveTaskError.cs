using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.ArchiveTask;

[Union]
public partial record ArchiveTaskError
{
    partial record TaskNotFound;

    partial record Infrastructure(InfrastructureError Error);
}
