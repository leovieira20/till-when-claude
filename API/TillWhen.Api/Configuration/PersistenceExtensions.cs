using JasperFx.Events.Daemon;
using Marten;
using TillWhen.Modules.Projects;
using TillWhen.Modules.Tasks;

namespace TillWhen.Api.Configuration;

/// <summary>
/// Wires Postgres (via Aspire's Npgsql data source) and Marten as the event store,
/// applying each module's projection configuration.
/// </summary>
public static class PersistenceExtensions
{
    public const string DatabaseConnectionName = "tillwhendb";

    public static WebApplicationBuilder AddPostgresWithMarten(this WebApplicationBuilder builder)
    {
        builder.AddNpgsqlDataSource(DatabaseConnectionName);

        builder.Services
            .AddMarten(opts => opts.ApplyTasksModule().ApplyProjectsModule())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .AddAsyncDaemon(DaemonMode.Solo);

        return builder;
    }
}
