namespace SecsMan.Plugins.Sdk;

public record PJobDeletedEvent(Guid ToolId, string Name) : INotification;

public record PJobCreatedEvent(Guid ToolId, string Name, string? Recipe = null, string? CJobName = null) : INotification;

public record PJobChangedEvent(
    Guid ToolId,
    string? CJobName,
    string Name,
    PJobStatusEnum Status,
    string? Recipe) : INotification;

public enum PJobStatusEnum
{
    Unknown,
    Waiting,
    Running,
    Queued,
    Processing,
    Completed,
    Stopping,
    Stopped,
    Cancelled,
    Aborting,
    Aborted,
}
