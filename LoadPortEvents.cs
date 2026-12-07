namespace SecsMan.Plugins.Sdk;

public record SlotMapChangedEvent(
    Guid ToolId,
    int LoadPortNumber,
    string CarrierId,
    IReadOnlyList<SlotMapItem> SlotMap,
    int? SlotCount = null) : INotification;

public sealed record SlotMapItem(string? LotId, string SubstrateId, int? SlotNumber = null);

public record LoadPortAccessModeChangedEvent(
    Guid ToolId,
    int LoadPortNumber,
    string AccessMode) : INotification;

public record LoadPortChangedEvent(
    Guid ToolId,
    string Name,
    string State,
    string? CarrierId,
    string? LotId,
    int SlotCount) : INotification;

public record WaferSlotChangedEvent(
    Guid ToolId,
    string LoadPortName,
    int SlotNumber,
    string State) : INotification;

public record SubstrateSlotChangedEvent(
    Guid ToolId,
    string LoadPortName,
    int SlotNumber,
    string State) : INotification;
