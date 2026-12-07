namespace SecsMan.Plugins.Sdk;

public interface ISecsManPlugin : IAsyncDisposable
{
    string Name => GetType().Name;
    string Version => GetType().Assembly.GetName().Version?.ToString() ?? "1.0";

    ValueTask OnLoadedAsync(PluginContext pluginCtx, CancellationToken ct) => ValueTask.CompletedTask;

    Task RunAsync(PluginRunningContext runningCtx, CancellationToken ct);

    ValueTask OnUnloadingAsync(CancellationToken ct) => ValueTask.CompletedTask;

    ValueTask IAsyncDisposable.DisposeAsync() => ValueTask.CompletedTask;
}

public sealed record PluginContext(
    Guid ToolId,
    Guid PluginId,
    string PluginDirectory,
    string AssemblyPath,
    ILogger Logger,
    IPublisher Publisher);

public sealed record PluginRunningContext(
    Guid ToolId,
    IPluginSecsSession Secs,
    ILogger Logger,
    IPublisher Publisher,
    IPluginDefinitionCache DefinitionCache,
    IConfiguration Configuration);

public sealed record PluginLogEvent(
    Guid ToolId,
    string Version,
    LogLevel Level,
    string Message,
    DateTimeOffset OccurredAt) : INotification;

// Publish to ask SECSMan to hot-replace this plugin with the Tool's pending candidate, without stopping the runner
// or restarting SECSMan. SECSMan then completes the primary message stream, so let RunAsync return after the current
// message is handled (it is cancelled if it has not returned within a short grace period). SECSMan unloads this plugin,
// loads the candidate and runs it; if the candidate fails to load, this plugin is loaded and run again.
public sealed record PluginReplacementRequestedEvent(
    Guid ToolId,
    string Version,
    string? Reason,
    DateTimeOffset OccurredAt) : INotification;

public interface IPluginDefinitionCache
{
    /// <summary>Returns validated tool definitions, or null when the tool is not found.</summary>
    /// <exception cref="InvalidOperationException">The definition graph is invalid.</exception>
    Task<PluginDefinitionSet?> GetDefinitionSetAsync(Guid toolId, CancellationToken ct = default);
}
