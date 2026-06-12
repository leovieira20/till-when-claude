using Marten;
using Microsoft.Extensions.DependencyInjection;

namespace TillWhen.Tasks.BddTests.Support;

/// <summary>
/// Gives steps direct access to the events appended to a task's stream, so scenarios
/// can assert on what was persisted without going through the Api's read models.
/// </summary>
public sealed class EventStoreContext
{
    public async Task<IReadOnlyList<object>> FetchEventsAsync(Guid streamId)
    {
        var store = TestRunHooks.Factory.Services.GetRequiredService<IDocumentStore>();

        await using var session = store.LightweightSession();
        var events = await session.Events.FetchStreamAsync(streamId);

        return events.Select(e => e.Data).ToList();
    }
}
