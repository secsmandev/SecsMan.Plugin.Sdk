namespace SecsMan.Plugins.Sdk;

public record EqpCommChangedEvent(Guid ToolId, EqpCommEnum Comm) : INotification;

public record EqpControlChangedEvent(Guid ToolId, EqpControlEnum Control) : INotification;

public record EqpAlarmChangedEvent(Guid ToolId, int Count) : INotification;

public record LoadPortsUsedChangedEvent(Guid ToolId, int Used) : INotification;

public record CarrierCountChangedEvent(Guid ToolId, int Count) : INotification;

public record CJobCountChangedEvent(Guid ToolId, int Count) : INotification;

public record PJobCountChangedEvent(Guid ToolId, int Count) : INotification;

public enum EqpCommEnum { Unknown, Offline, Online }

public enum EqpControlEnum { Unknown, Local, Remote }
