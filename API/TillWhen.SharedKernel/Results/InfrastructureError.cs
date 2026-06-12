namespace TillWhen.SharedKernel.Results;

/// <summary>
/// A failure caused by an external dependency (database, network, etc.) rather than
/// a domain rule. Every error union for an operation that touches the outside world
/// must include a case wrapping this, so it can be translated to a 500 response.
/// </summary>
public sealed record InfrastructureError(string Message);
