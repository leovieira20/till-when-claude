using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;

[Union]
public partial record UpdateAllowanceSettingsError
{
    partial record Infrastructure(InfrastructureError Error);
}
