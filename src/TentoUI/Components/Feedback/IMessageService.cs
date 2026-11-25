using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the visual severity and icon style of a toast message.
/// </summary>
public enum MessageType
{
    /// <summary>Informational message.</summary>
    Info,
    /// <summary>Success message.</summary>
    Success,
    /// <summary>Warning message.</summary>
    Warning,
    /// <summary>Error message.</summary>
    Error,
    /// <summary>Loading indicator message.</summary>
    Loading
}

/// <summary>
/// Configuration options for displaying a toast message via <see cref="IMessageService"/>.
/// </summary>
public class MessageOptions
{
    /// <summary>Gets or sets the text content of the message.</summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>Gets or sets an optional custom template for the message content.</summary>
    public RenderFragment? ContentTemplate { get; set; }
    /// <summary>Gets or sets the message severity type.</summary>
    public MessageType Type { get; set; } = MessageType.Info;
    /// <summary>Gets or sets the auto-dismiss duration in seconds. Zero or negative disables auto-dismiss.</summary>
    public double DurationSeconds { get; set; } = 3.0;
    /// <summary>Gets or sets an optional callback invoked when the message closes.</summary>
    public Action? OnClose { get; set; }
}

/// <summary>
/// Handle to an active toast message allowing programmatic update or dismissal.
/// </summary>
public interface IMessageRef
{
    /// <summary>Gets the unique identifier of the message.</summary>
    Guid Id { get; }
    /// <summary>Closes and removes the message.</summary>
    void Close();
    /// <summary>
    /// Updates the message content, type, or auto-dismiss duration.
    /// </summary>
    /// <param name="content">The new text content.</param>
    /// <param name="type">An optional new message type.</param>
    /// <param name="durationSeconds">An optional new auto-dismiss duration in seconds.</param>
    void Update(string content, MessageType? type = null, double? durationSeconds = null);
}

/// <summary>
/// Represents an active toast message managed by <see cref="MessageService"/>.
/// </summary>
public class MessageItem : IMessageRef
{
    private readonly MessageService _service;
    private readonly object _itemLock = new();
    private CancellationTokenSource? _cts;
    private bool _isClosed;

    /// <summary>Gets the unique identifier of the message.</summary>
    public Guid Id { get; } = Guid.NewGuid();
    /// <summary>Gets the current text content of the message.</summary>
    public string Content { get; private set; }
    /// <summary>Gets the optional custom content template.</summary>
    public RenderFragment? ContentTemplate { get; private set; }
    /// <summary>Gets the current message type.</summary>
    public MessageType Type { get; private set; }
    /// <summary>Gets the auto-dismiss duration in seconds.</summary>
    public double DurationSeconds { get; private set; }
    /// <summary>Gets the optional callback invoked when the message closes.</summary>
    public Action? OnClose { get; }

    /// <summary>
    /// Initializes a new <see cref="MessageItem"/> and starts its auto-dismiss timer.
    /// </summary>
    /// <param name="options">The message configuration options.</param>
    /// <param name="service">The owning message service.</param>
    public MessageItem(MessageOptions options, MessageService service)
    {
        _service = service;
        Content = options.Content;
        ContentTemplate = options.ContentTemplate;
        Type = options.Type;
        DurationSeconds = options.DurationSeconds;
        OnClose = options.OnClose;

        StartTimer();
    }

    private void StartTimer()
    {
        if (DurationSeconds <= 0) return;
        lock (_itemLock)
        {
            if (_isClosed) return;
            _cts = new CancellationTokenSource();
            _ = Task.Delay(TimeSpan.FromSeconds(DurationSeconds), _cts.Token)
                .ContinueWith(t =>
                {
                    if (!t.IsCanceled)
                    {
                        Close();
                    }
                }, TaskScheduler.Default);
        }
    }

    /// <summary>
    /// Closes the message, cancels any pending timer, and invokes <see cref="OnClose"/>.
    /// </summary>
    public void Close()
    {
        Action? onCloseAction = null;
        lock (_itemLock)
        {
            if (_isClosed) return;
            _isClosed = true;

            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
            }
            catch (ObjectDisposedException)
            {
                // Timer already disposed concurrently
            }
            _cts = null;
            onCloseAction = OnClose;
        }

        onCloseAction?.Invoke();
        _service.Remove(Id);
    }

    /// <summary>
    /// Updates the message content, type, or auto-dismiss duration and resets the timer.
    /// </summary>
    /// <param name="content">The new text content.</param>
    /// <param name="type">An optional new message type.</param>
    /// <param name="durationSeconds">An optional new auto-dismiss duration in seconds.</param>
    public void Update(string content, MessageType? type = null, double? durationSeconds = null)
    {
        lock (_itemLock)
        {
            if (_isClosed) return;

            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
            }
            catch (ObjectDisposedException)
            {
                // Timer already disposed concurrently
            }
            _cts = null;

            Content = content;
            if (type.HasValue) Type = type.Value;
            if (durationSeconds.HasValue) DurationSeconds = durationSeconds.Value;

            StartTimer();
        }

        _service.NotifyChange();
    }
}

/// <summary>
/// Service for displaying global toast messages.
/// </summary>
public interface IMessageService
{
    /// <summary>Occurs when the active message collection changes.</summary>
    event Action? OnChange;
    /// <summary>Gets a snapshot of currently active messages.</summary>
    IReadOnlyList<MessageItem> Messages { get; }

    /// <summary>
    /// Displays a success toast message.
    /// </summary>
    /// <param name="content">The message text.</param>
    /// <param name="durationSeconds">The auto-dismiss duration in seconds.</param>
    /// <param name="onClose">An optional callback invoked when the message closes.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Success(string content, double durationSeconds = 3, Action? onClose = null);

    /// <summary>
    /// Displays an error toast message.
    /// </summary>
    /// <param name="content">The message text.</param>
    /// <param name="durationSeconds">The auto-dismiss duration in seconds.</param>
    /// <param name="onClose">An optional callback invoked when the message closes.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Error(string content, double durationSeconds = 3, Action? onClose = null);

    /// <summary>
    /// Displays an informational toast message.
    /// </summary>
    /// <param name="content">The message text.</param>
    /// <param name="durationSeconds">The auto-dismiss duration in seconds.</param>
    /// <param name="onClose">An optional callback invoked when the message closes.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Info(string content, double durationSeconds = 3, Action? onClose = null);

    /// <summary>
    /// Displays a warning toast message.
    /// </summary>
    /// <param name="content">The message text.</param>
    /// <param name="durationSeconds">The auto-dismiss duration in seconds.</param>
    /// <param name="onClose">An optional callback invoked when the message closes.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Warning(string content, double durationSeconds = 3, Action? onClose = null);

    /// <summary>
    /// Displays a loading toast message.
    /// </summary>
    /// <param name="content">The message text.</param>
    /// <param name="durationSeconds">The auto-dismiss duration in seconds. Defaults to 0 (manual close).</param>
    /// <param name="onClose">An optional callback invoked when the message closes.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Loading(string content, double durationSeconds = 0, Action? onClose = null);

    /// <summary>
    /// Displays a toast message using the specified options.
    /// </summary>
    /// <param name="options">The message configuration options.</param>
    /// <returns>A reference handle to the created message.</returns>
    IMessageRef Open(MessageOptions options);

    /// <summary>
    /// Clears all active toast messages.
    /// </summary>
    void Destroy();
}

/// <summary>
/// Default scoped implementation of <see cref="IMessageService"/>.
/// </summary>
public class MessageService : IMessageService
{
    private readonly object _lock = new();
    private readonly System.Collections.Generic.List<MessageItem> _messages = new();
    /// <inheritdoc />
    public event Action? OnChange;

    /// <inheritdoc />
    public IReadOnlyList<MessageItem> Messages
    {
        get
        {
            lock (_lock)
            {
                return _messages.ToList();
            }
        }
    }

    /// <inheritdoc />
    public IMessageRef Open(MessageOptions options)
    {
        var item = new MessageItem(options, this);
        lock (_lock)
        {
            _messages.Add(item);
        }
        OnChange?.Invoke();
        return item;
    }

    /// <inheritdoc />
    public IMessageRef Success(string content, double durationSeconds = 3, Action? onClose = null) =>
        Open(new MessageOptions { Content = content, Type = MessageType.Success, DurationSeconds = durationSeconds, OnClose = onClose });

    /// <inheritdoc />
    public IMessageRef Error(string content, double durationSeconds = 3, Action? onClose = null) =>
        Open(new MessageOptions { Content = content, Type = MessageType.Error, DurationSeconds = durationSeconds, OnClose = onClose });

    /// <inheritdoc />
    public IMessageRef Info(string content, double durationSeconds = 3, Action? onClose = null) =>
        Open(new MessageOptions { Content = content, Type = MessageType.Info, DurationSeconds = durationSeconds, OnClose = onClose });

    /// <inheritdoc />
    public IMessageRef Warning(string content, double durationSeconds = 3, Action? onClose = null) =>
        Open(new MessageOptions { Content = content, Type = MessageType.Warning, DurationSeconds = durationSeconds, OnClose = onClose });

    /// <inheritdoc />
    public IMessageRef Loading(string content, double durationSeconds = 0, Action? onClose = null) =>
        Open(new MessageOptions { Content = content, Type = MessageType.Loading, DurationSeconds = durationSeconds, OnClose = onClose });

    internal void Remove(Guid id)
    {
        bool removed = false;
        lock (_lock)
        {
            var item = _messages.FirstOrDefault(m => m.Id == id);
            if (item != null)
            {
                _messages.Remove(item);
                removed = true;
            }
        }

        if (removed)
        {
            OnChange?.Invoke();
        }
    }

    internal void NotifyChange() => OnChange?.Invoke();

    /// <inheritdoc />
    public void Destroy()
    {
        lock (_lock)
        {
            _messages.Clear();
        }
        OnChange?.Invoke();
    }
}
