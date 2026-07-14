using FastEndpoints;
using Marten;
using TillWhen.Modules.Tasks.Domain;
using TillWhen.SharedKernel.Results;

namespace TillWhen.Modules.Tasks.Features.CreateTask;

public sealed class CreateTaskHandler(IDocumentSession session)
    : ICommandHandler<CreateTaskCommand, Result<CreateTaskResult, CreateTaskError>>
{
    public async Task<Result<CreateTaskResult, CreateTaskError>> ExecuteAsync(CreateTaskCommand command, CancellationToken ct)
    {
        var taskId = Guid.NewGuid();
        var taskCreated = new TaskCreated(taskId, command.Name, command.EstimateHours, command.AllowanceHours, command.Priority, command.ProjectId, command.Status, DateTimeOffset.UtcNow);

        try
        {
            session.Events.StartStream<TaskAggregate>(taskId, taskCreated);
            await session.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            CreateTaskError error = new CreateTaskError.Infrastructure(new InfrastructureError(ex.Message));
            return error;
        }

        return new CreateTaskResult(taskId);
    }
}
