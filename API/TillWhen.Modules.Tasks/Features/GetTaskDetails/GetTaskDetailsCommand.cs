using FastEndpoints;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.GetTaskDetails;

public sealed record GetTaskDetailsCommand(Guid TaskId) : ICommand<Result<GetTaskDetailsResult, GetTaskDetailsError>>;

public sealed record TaskLinkDetail(Guid TaskId, string Name, TaskLinkType LinkType);

public sealed record GetTaskDetailsResult(
    Guid TaskId,
    string Name,
    double EstimateHours,
    double AllowanceHours,
    int Priority,
    IReadOnlyList<TaskLinkDetail> Links);
