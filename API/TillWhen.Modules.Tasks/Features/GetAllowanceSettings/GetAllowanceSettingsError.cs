using Dunet;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetAllowanceSettings;

[Union]
public partial record GetAllowanceSettingsError
{
    partial record Infrastructure(InfrastructureError Error);
}
