namespace SecsMan.Plugins.Sdk;

public record CarrierChangedEvent(
    Guid ToolId,
    int LoadPortNumber,
    CarrierChangeEnum Change,
    string? CarrierId = null) : INotification;

public enum CarrierChangeEnum
{
    Placed,
    Removed,
    IdRead,
    Clamped,
    Unclamped,
    ReadyToUnload,
    IdReadFailed,
    Verified,
    Stopped,
    SlotMapVerified,
    SlotMapVerificationFailed,
    Completed
}
