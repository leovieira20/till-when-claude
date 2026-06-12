namespace TillWhen.Tasks.BddTests.Support;

/// <summary>
/// Per-scenario HTTP client talking to an in-memory instance of the Api, backed by a
/// dedicated Postgres Testcontainer shared across the whole test run.
/// </summary>
public sealed class ApiClientContext
{
    public HttpClient Client { get; } = TestRunHooks.Factory.CreateClient();

    public HttpResponseMessage? LastResponse { get; set; }
}
