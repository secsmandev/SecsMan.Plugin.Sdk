namespace SecsMan.Plugins.Sdk;

public record CJobCreatedEvent(
    Guid ToolId, 
    string Name, 
    IReadOnlyList<string>? PJobNames = null) : INotification;

public record CJobChangedEvent(
    Guid ToolId, 
    string Name, 
    CJobStatusEnum Status, 
    IReadOnlyList<string>? PJobNames = null) : INotification;

public record CJobDeletedEvent(Guid ToolId, string Name) : INotification;

public record CJobPJobsChangedEvent(Guid ToolId, string Name, IReadOnlyList<string> PJobNames) : INotification;

public enum CJobStatusEnum
{
    Unknown,
    Waiting,
    Running,
    Queued,
    Selected,
    Deselected,
    Completed,
    Stopping,
    Stopped,
    Cancelled,
    Aborting,
    Aborted,
}
