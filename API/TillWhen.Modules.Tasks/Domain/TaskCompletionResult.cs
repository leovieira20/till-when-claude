using Dunet;

namespace TillWhen.Modules.Tasks.Domain;

/// <summary>
/// The outcome of asking a <see cref="TaskAggregate"/> to complete itself: either the
/// event that should be appended to its stream, or the reason it refused.
/// </summary>
[Union]
public partial record TaskCompletionResult
{
    partial record Completed(TaskCompleted Event);

    partial record AlreadyDone;
}

public static class TaskCompletionResultExtensions
{
    /// <summary>
    /// Reduces a <see cref="TaskCompletionResult"/> to a single value by handling both
    /// the completed and already-done cases.
    /// </summary>
    public static TResult Then<TResult>(
        this TaskCompletionResult result,
        Func<TaskCompletionResult.Completed, TResult> completed,
        Func<TaskCompletionResult.AlreadyDone, TResult> alreadyDone)
        => result.Match(completed, alreadyDone);
}
