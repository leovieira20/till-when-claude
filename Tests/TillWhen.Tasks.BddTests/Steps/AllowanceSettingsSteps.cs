using System.Net.Http.Json;
using Reqnroll;
using TillWhen.Modules.Tasks.Features.GetAllowanceSettings;
using TillWhen.Modules.Tasks.Features.UpdateAllowanceSettings;
using TillWhen.Tasks.BddTests.Support;

namespace TillWhen.Tasks.BddTests.Steps;

[Binding]
public sealed class AllowanceSettingsSteps(ApiClientContext api)
{
    private double? _dailyAllowanceLimitHours;

    [When("I view the allowance settings")]
    public async Task WhenIViewTheAllowanceSettings()
    {
        var response = await api.Client.GetAsync("/allowance-settings");
        response.EnsureSuccessStatusCode();

        var settings = await response.Content.ReadFromJsonAsync<AllowanceSettingsResult>();
        _dailyAllowanceLimitHours = settings!.DailyAllowanceLimitHours;
    }

    [Given(@"the daily allowance limit is (.*) hours")]
    [When(@"I set the daily allowance limit to (.*) hours")]
    [Then(@"I set the daily allowance limit to (.*) hours")]
    public async Task WhenISetTheDailyAllowanceLimit(double hours)
    {
        var response = await api.Client.PutAsJsonAsync("/allowance-settings", new UpdateAllowanceSettingsRequest
        {
            DailyAllowanceLimitHours = hours,
        });
        response.EnsureSuccessStatusCode();

        var settings = await response.Content.ReadFromJsonAsync<UpdateAllowanceSettingsResponse>();
        _dailyAllowanceLimitHours = settings!.DailyAllowanceLimitHours;
    }

    [Then(@"the daily allowance limit is (.*) hours")]
    public async Task ThenTheDailyAllowanceLimitIs(double hours)
    {
        await Assert.That(_dailyAllowanceLimitHours).IsEqualTo(hours);
    }
}
