using System.Text.Json.Serialization;

namespace TillWhen.Modules.Tasks.Domain;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TaskItemStatus
{
    Backlog,
    InProgress,
    Done,
    Blocked,
    Cancelled,
}
