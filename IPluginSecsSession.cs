namespace SecsMan.Plugins.Sdk;

public interface IPluginSecsSession
{
    Task<XElement?> SendAsync(XElement xMsg, CancellationToken ct = default);

    IAsyncEnumerable<IPluginPrimaryMessage> ReceivePrimaryMessagesAsync(CancellationToken ct = default);
}

public interface IPluginPrimaryMessage
{
    XElement XMessage { get; }

    uint SystemBytes { get; }

    bool ReplyExpected { get; }

    Task<bool> TryReplyAsync(XElement? xReply = null, CancellationToken ct = default);
}
