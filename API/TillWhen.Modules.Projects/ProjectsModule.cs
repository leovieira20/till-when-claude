using JasperFx.Events.Projections;
using Marten;
using TillWhen.Modules.Projects.Domain;

namespace TillWhen.Modules.Projects;

/// <summary>
/// Entry point for wiring this module's Marten projections into the host's document store.
/// </summary>
public static class ProjectsModule
{
    public static StoreOptions ApplyProjectsModule(this StoreOptions options)
    {
        options.Projections.Snapshot<ProjectAggregate>(SnapshotLifecycle.Inline);

        return options;
    }
}
