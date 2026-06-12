using Microsoft.AspNetCore.Mvc.Testing;

namespace TillWhen.Tasks.BddTests.Support;

public sealed class TillWhenWebApplicationFactory : WebApplicationFactory<Program>
{
    public TillWhenWebApplicationFactory(string connectionString)
    {
        // Program.cs reads the connection string while building the WebApplicationBuilder,
        // before WebApplicationFactory's ConfigureWebHost hooks get a chance to run. The
        // environment variable is picked up by WebApplication.CreateBuilder's default
        // configuration sources, so it must be set before the host is first created.
        Environment.SetEnvironmentVariable("ConnectionStrings__tillwhendb", connectionString);
    }
}
