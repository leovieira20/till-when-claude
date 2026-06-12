using Reqnroll;
using Testcontainers.PostgreSql;

namespace TillWhen.Tasks.BddTests.Support;

[Binding]
public static class TestRunHooks
{
    private static PostgreSqlContainer? _postgres;
    private static TillWhenWebApplicationFactory? _factory;

    public static TillWhenWebApplicationFactory Factory =>
        _factory ?? throw new InvalidOperationException("The test run has not been initialized yet.");

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        _postgres = new PostgreSqlBuilder("postgres:17-alpine")
            .Build();

        await _postgres.StartAsync();

        _factory = new TillWhenWebApplicationFactory(_postgres.GetConnectionString());

        // Force the host to start now, while scenarios run sequentially. TUnit runs
        // scenarios in parallel, and WebApplicationFactory's lazy host startup is not
        // safe to trigger concurrently from multiple scenarios at once.
        using var warmupClient = _factory.CreateClient();
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (_postgres is not null)
        {
            await _postgres.DisposeAsync();
        }
    }
}
