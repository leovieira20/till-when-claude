using Dunet;

namespace TillWhen.SharedKernel.Results;

/// <summary>
/// A closed result of an operation: either a <typeparamref name="TValue"/> on success,
/// or a <typeparamref name="TError"/> describing why it failed. <c>Match</c>/<c>MatchAsync</c>
/// require a delegate for both cases, so callers can't forget to handle errors.
/// </summary>
[Union]
public partial record Result<TValue, TError>
{
    partial record Success(TValue Value);

    partial record Failure(TError Error);
}
