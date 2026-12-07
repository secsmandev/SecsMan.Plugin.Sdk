namespace SecsMan.Plugins.Sdk;

public sealed record PluginDefinitionSet(
    IReadOnlyList<PluginCeidSpec> Ceids,
    IReadOnlyList<PluginReportIdSpec> ReportIds,
    IReadOnlyList<PluginSvidSpec> Svids,
    IReadOnlyList<PluginIdValueSpec> Ecids,
    IReadOnlyList<PluginIdValueSpec> Dvids,
    IReadOnlyList<PluginCustomConfigSpec> CustomConfigs);

/// <summary>An ECID or DVID definition. <see cref="Value"/> is the configured value text, not the identifier.</summary>
public sealed record PluginIdValueSpec(
    uint Id,
    string Name,
    string Value,
    bool Disabled,
    string? Comment);

public sealed record PluginCustomConfigSpec(
    string Name,
    string Value,
    string? Comment);

public sealed record PluginCeidSpec(
    uint Value,
    string? EventName,
    bool Disabled,
    string? Comment,
    IReadOnlyList<uint> ReportIds);

public sealed record PluginReportIdSpec(
    uint Value,
    IReadOnlyList<uint> Svids);

public sealed record PluginSvidSpec(
    uint Value,
    string Name,
    string? Comment);
