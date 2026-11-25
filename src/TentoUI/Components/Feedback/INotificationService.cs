using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the visual severity and icon style of a notification card.
/// </summary>
public enum NotificationType
{
    /// <summary>Informational notification.</summary>
    Info,
    /// <summary>Success notification.</summary>
    Success,
    /// <summary>Warning notification.</summary>
    Warning,
    /// <summary>Error notification.</summary>
    Error,
    /// <summary>Notification without a status icon.</summary>
    None
}

/// <summary>
/// Specifies the viewport corner where a notification card is anchored.
/// </summary>
public enum NotificationPlacement
{
    /// <summary>Top-right corner of the viewport.</summary>
    TopRight,
    /// <summary>Top-left corner of the viewport.</summary>
    TopLeft,
    /// <summary>Bottom-right corner of the viewport.</summary>
    BottomRight,
    /// <summary>Bottom-left corner of the viewport.</summary>
    BottomLeft
}

/// <summary>
/// Configuration options for displaying a notification via <see cref="INotificationService"/>.
/// </summary>
public class NotificationOptions
{
    /// <summary>Gets or sets an optional unique key used to update or close a specific notification.</summary>
    public string? Key { get; set; }
    /// <summary>Gets or sets the notification heading text.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets an optional custom template for the notification heading.</summary>
    public RenderFragment? TitleTemplate { get; set; }
    /// <summary>Gets or sets the notification body text.</summary>
    public string? Description { get; set; }
    /// <summary>Gets or sets an optional custom template for the notification body.</summary>
    public RenderFragment? DescriptionTemplate { get; set; }
    /// <summary>Gets or sets the notification severity type.</summary>
    public NotificationType Type { get; set; } = NotificationType.Info;
    /// <summary>Gets or sets the screen corner where the notification is displayed.</summary>
    public NotificationPlacement Placement { get; set; } = NotificationPlacement.TopRight;
    /// <summary>Gets or sets the auto-dismiss duration in seconds. Zero or negative disables auto-dismiss.</summary>
    public double DurationSeconds { get; set; } = 4.5;
    /// <summary>Gets or sets an optional custom icon fragment.</summary>
    public RenderFragment? Icon { get; set; }
    /// <summary>Gets or sets an optional action button fragment rendered in the notification footer.</summary>
    public RenderFragment? Btn { get; set; }
    /// <summary>Gets or sets an optional callback invoked when the notification closes.</summary>
    public Action? OnClose { get; set; }
}

/// <summary>
/// Represents an active notification card managed by <see cref="NotificationService"/>.
/// </summary>
public class NotificationItem
{
    private readonly NotificationService _service;
    private readonly object _lock = new();
    private CancellationTokenSource? _cts;
    private bool _isClosed;

    /// <summary>Gets the unique key identifying the notification.</summary>
    public string Key { get; }
    /// <summary>Gets or sets the notification heading text.</summary>
    public string Title { get; set; }
    /// <summary>Gets or sets the optional custom heading template.</summary>
    public RenderFragment? TitleTemplate { get; set; }
    /// <summary>Gets or sets the notification body text.</summary>
    public string? Description { get; set; }
    /// <summary>Gets or sets the optional custom body template.</summary>
    public RenderFragment? DescriptionTemplate { get; set; }
    /// <summary>Gets or sets the notification severity type.</summary>
    public NotificationType Type { get; set; }
    /// <summary>Gets or sets the screen placement of the notification.</summary>
    public NotificationPlacement Placement { get; set; }
    /// <summary>Gets or sets the auto-dismiss duration in seconds.</summary>
    public double DurationSeconds { get; set; }
    /// <summary>Gets or sets the optional custom icon fragment.</summary>
    public RenderFragment? Icon { get; set; }
    /// <summary>Gets or sets the optional action button fragment.</summary>
    public RenderFragment? Btn { get; set; }
    /// <summary>Gets the optional callback invoked when the notification closes.</summary>
    public Action? OnClose { get; }

    /// <summary>
    /// Initializes a new <see cref="NotificationItem"/> and starts its auto-dismiss timer.
    /// </summary>
    /// <param name="options">The notification configuration options.</param>
    /// <param name="service">The owning notification service.</param>
    public NotificationItem(NotificationOptions options, NotificationService service)
    {
        _service = service;
        Key = !string.IsNullOrEmpty(options.Key) ? options.Key : Guid.NewGuid().ToString("N");
        Title = options.Title;
        TitleTemplate = options.TitleTemplate;
        Description = options.Description;
        DescriptionTemplate = options.DescriptionTemplate;
        Type = options.Type;
        Placement = options.Placement;
        DurationSeconds = options.DurationSeconds;
        Icon = options.Icon;
        Btn = options.Btn;
        OnClose = options.OnClose;

        StartTimer();
    }

    private void StartTimer()
    {
        if (DurationSeconds <= 0) return;
        lock (_lock)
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
    /// Closes the notification, cancels any pending timer, and invokes <see cref="OnClose"/>.
    /// </summary>
    public void Close()
    {
        Action? onCloseAction = null;
        lock (_lock)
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
        _service.Remove(Key);
    }
}

/// <summary>
/// Service for displaying global notification cards.
/// </summary>
public interface INotificationService
{
    /// <summary>Occurs when the active notification collection changes.</summary>
    event Action? OnChange;
    /// <summary>Gets a snapshot of currently active notifications.</summary>
    IReadOnlyList<NotificationItem> Notifications { get; }

    /// <summary>
    /// Displays a notification using the specified options.
    /// </summary>
    /// <param name="options">The notification configuration options.</param>
    /// <returns>The created notification item.</returns>
    NotificationItem Open(NotificationOptions options);

    /// <summary>
    /// Displays a success notification.
    /// </summary>
    /// <param name="title">The notification heading.</param>
    /// <param name="description">Optional body text.</param>
    /// <param name="duration">Auto-dismiss duration in seconds.</param>
    /// <param name="placement">Viewport corner placement.</param>
    /// <param name="onClose">Optional callback invoked when closed.</param>
    /// <returns>The created notification item.</returns>
    NotificationItem Success(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null);

    /// <summary>
    /// Displays an informational notification.
    /// </summary>
    /// <param name="title">The notification heading.</param>
    /// <param name="description">Optional body text.</param>
    /// <param name="duration">Auto-dismiss duration in seconds.</param>
    /// <param name="placement">Viewport corner placement.</param>
    /// <param name="onClose">Optional callback invoked when closed.</param>
    /// <returns>The created notification item.</returns>
    NotificationItem Info(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null);

    /// <summary>
    /// Displays a warning notification.
    /// </summary>
    /// <param name="title">The notification heading.</param>
    /// <param name="description">Optional body text.</param>
    /// <param name="duration">Auto-dismiss duration in seconds.</param>
    /// <param name="placement">Viewport corner placement.</param>
    /// <param name="onClose">Optional callback invoked when closed.</param>
    /// <returns>The created notification item.</returns>
    NotificationItem Warning(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null);

    /// <summary>
    /// Displays an error notification.
    /// </summary>
    /// <param name="title">The notification heading.</param>
    /// <param name="description">Optional body text.</param>
    /// <param name="duration">Auto-dismiss duration in seconds.</param>
    /// <param name="placement">Viewport corner placement.</param>
    /// <param name="onClose">Optional callback invoked when closed.</param>
    /// <returns>The created notification item.</returns>
    NotificationItem Error(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null);

    /// <summary>
    /// Closes an active notification by its unique key.
    /// </summary>
    /// <param name="key">The notification key.</param>
    void Close(string key);

    /// <summary>
    /// Clears all active notifications.
    /// </summary>
    void Destroy();
}

/// <summary>
/// Default scoped implementation of <see cref="INotificationService"/>.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly object _lock = new();
    private readonly System.Collections.Generic.List<NotificationItem> _notifications = new();
    /// <inheritdoc />
    public event Action? OnChange;

    /// <inheritdoc />
    public IReadOnlyList<NotificationItem> Notifications
    {
        get
        {
            lock (_lock)
            {
                return _notifications.ToList();
            }
        }
    }

    /// <inheritdoc />
    public NotificationItem Open(NotificationOptions options)
    {
        NotificationItem item;
        lock (_lock)
        {
            if (!string.IsNullOrEmpty(options.Key))
            {
                var existing = _notifications.FirstOrDefault(n => n.Key == options.Key);
                if (existing != null)
                {
                    existing.Close();
                }
            }
            item = new NotificationItem(options, this);
            _notifications.Add(item);
        }
        OnChange?.Invoke();
        return item;
    }

    /// <inheritdoc />
    public NotificationItem Success(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null) =>
        Open(new NotificationOptions { Title = title, Description = description, Type = NotificationType.Success, DurationSeconds = duration, Placement = placement, OnClose = onClose });

    /// <inheritdoc />
    public NotificationItem Info(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null) =>
        Open(new NotificationOptions { Title = title, Description = description, Type = NotificationType.Info, DurationSeconds = duration, Placement = placement, OnClose = onClose });

    /// <inheritdoc />
    public NotificationItem Warning(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null) =>
        Open(new NotificationOptions { Title = title, Description = description, Type = NotificationType.Warning, DurationSeconds = duration, Placement = placement, OnClose = onClose });

    /// <inheritdoc />
    public NotificationItem Error(string title, string? description = null, double duration = 4.5, NotificationPlacement placement = NotificationPlacement.TopRight, Action? onClose = null) =>
        Open(new NotificationOptions { Title = title, Description = description, Type = NotificationType.Error, DurationSeconds = duration, Placement = placement, OnClose = onClose });

    /// <inheritdoc />
    public void Close(string key)
    {
        NotificationItem? target;
        lock (_lock)
        {
            target = _notifications.FirstOrDefault(n => n.Key == key);
        }
        target?.Close();
    }

    internal void Remove(string key)
    {
        bool removed = false;
        lock (_lock)
        {
            var item = _notifications.FirstOrDefault(n => n.Key == key);
            if (item != null)
            {
                _notifications.Remove(item);
                removed = true;
            }
        }
        if (removed)
        {
            OnChange?.Invoke();
        }
    }

    /// <inheritdoc />
    public void Destroy()
    {
        lock (_lock)
        {
            _notifications.Clear();
        }
        OnChange?.Invoke();
    }
}
