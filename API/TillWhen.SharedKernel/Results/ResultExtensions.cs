namespace TillWhen.SharedKernel.Results;

/// <summary>
/// Functional helpers for chaining <see cref="Result{TValue,TError}"/>-returning steps
/// without manually unwrapping each one.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Runs <paramref name="next"/> if <paramref name="result"/> succeeded, short-circuiting
    /// with the existing error otherwise.
    /// </summary>
    public static async Task<Result<TNext, TError>> Then<TValue, TNext, TError>(
        this Task<Result<TValue, TError>> result,
        Func<TValue, Task<Result<TNext, TError>>> next)
    {
        return await (await result).Match(
            success => next(success.Value),
            failure => Task.FromResult<Result<TNext, TError>>(failure.Error));
    }

    /// <summary>
    /// Runs the synchronous <paramref name="next"/> if <paramref name="result"/> succeeded,
    /// short-circuiting with the existing error otherwise.
    /// </summary>
    public static async Task<Result<TNext, TError>> Then<TValue, TNext, TError>(
        this Task<Result<TValue, TError>> result,
        Func<TValue, Result<TNext, TError>> next)
    {
        return (await result).Match(
            success => next(success.Value),
            failure => failure.Error);
    }
}
