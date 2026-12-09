using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the visual severity and behavior preset of an imperative modal dialog.
/// </summary>
public enum ModalType
{
    /// <summary>Confirmation dialog with OK and Cancel actions.</summary>
    Confirm,
    /// <summary>Informational alert dialog.</summary>
    Info,
    /// <summary>Success alert dialog.</summary>
    Success,
    /// <summary>Warning alert dialog.</summary>
    Warning,
    /// <summary>Error alert dialog.</summary>
    Error
}

/// <summary>
/// Configuration options for opening an imperative confirmation/alert modal via <see cref="IModalService"/>.
/// </summary>
public class ModalConfirmOptions
{
    /// <summary>Gets or sets the modal header title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets the plain-text body content.</summary>
    public string? Content { get; set; }
    /// <summary>Gets or sets an optional custom template for the modal body.</summary>
    public RenderFragment? ContentTemplate { get; set; }
    /// <summary>Gets or sets the confirm button label.</summary>
    public string OkText { get; set; } = "OK";
    /// <summary>Gets or sets the cancel button label. Empty string hides the cancel button.</summary>
    public string CancelText { get; set; } = "Cancel";
    /// <summary>Gets or sets the visual style of the confirm button.</summary>
    public ButtonType OkType { get; set; } = ButtonType.Primary;
    /// <summary>Gets or sets whether the confirm button uses danger styling.</summary>
    public bool OkDanger { get; set; }
    /// <summary>Gets or sets the modal severity type.</summary>
    public ModalType Type { get; set; } = ModalType.Confirm;
    /// <summary>Gets or sets whether clicking the backdrop dismisses the modal.</summary>
    public bool MaskClosable { get; set; } = false;
    /// <summary>Gets or sets the CSS width of the modal dialog.</summary>
    public string Width { get; set; } = "416px";
}

/// <summary>
/// Configuration options for opening a custom Razor component inside an imperative modal via
/// <see cref="IModalService.ShowAsync{TComponent}(string, Dictionary{string, object?}?, ModalDialogOptions?)"/>.
/// </summary>
[Since("1.0.13")]
public class ModalDialogOptions
{
    /// <summary>Gets or sets the CSS width of the modal dialog (e.g., <c>"520px"</c>, <c>"640px"</c>).</summary>
    public string Width { get; set; } = "520px";
    /// <summary>Gets or sets whether clicking the backdrop dismisses the modal.</summary>
    public bool MaskClosable { get; set; } = true;
    /// <summary>Gets or sets whether the top-right close button is shown.</summary>
    public bool Closable { get; set; } = true;
    /// <summary>Gets or sets whether the modal is vertically centered.</summary>
    public bool Centered { get; set; } = true;
    /// <summary>Gets or sets whether to display the default modal footer buttons. Defaults to <c>false</c> so hosted form components control their own actions.</summary>
    public bool ShowFooter { get; set; } = false;
    /// <summary>Gets or sets the confirm button label when <see cref="ShowFooter"/> is <c>true</c>.</summary>
    public string OkText { get; set; } = "OK";
    /// <summary>Gets or sets the cancel button label when <see cref="ShowFooter"/> is <c>true</c>.</summary>
    public string CancelText { get; set; } = "Cancel";
    /// <summary>Gets or sets optional extra CSS classes applied to the modal container.</summary>
    public string? Class { get; set; }
}

/// <summary>
/// Represents the outcome of an imperative component modal opened via <see cref="IModalService"/>.
/// </summary>
[Since("1.0.13")]
public class ModalResult
{
    /// <summary>Gets a value indicating whether the modal was cancelled or dismissed without a confirmed result.</summary>
    public bool Cancelled { get; }
    /// <summary>Gets the optional payload returned when the modal was closed via <see cref="TentoModalReference.Close(object?)"/>.</summary>
    public object? Data { get; }

    /// <summary>Initializes a new <see cref="ModalResult"/>.</summary>
    /// <param name="cancelled">Whether the modal was cancelled.</param>
    /// <param name="data">Optional result payload.</param>
    protected ModalResult(bool cancelled, object? data = null)
    {
        Cancelled = cancelled;
        Data = data;
    }

    /// <summary>Creates a confirmed modal result carrying an optional <paramref name="data"/> payload.</summary>
    public static ModalResult Ok(object? data = null) => new(false, data);

    /// <summary>Creates a cancelled modal result.</summary>
    public static ModalResult Cancel() => new(true, null);
}

/// <summary>
/// Represents the strongly-typed outcome of an imperative component modal opened via <see cref="IModalService"/>.
/// </summary>
/// <typeparam name="T">The expected result payload type.</typeparam>
[Since("1.0.13")]
public sealed class ModalResult<T> : ModalResult
{
    /// <summary>Gets the strongly-typed result value, or <c>default</c> when cancelled.</summary>
    public new T? Data { get; }

    private ModalResult(bool cancelled, T? data) : base(cancelled, data)
    {
        Data = data;
    }

    /// <summary>Creates a confirmed typed modal result.</summary>
    public static ModalResult<T> Ok(T? data) => new(false, data);

    /// <summary>Creates a cancelled typed modal result.</summary>
    public new static ModalResult<T> Cancel() => new(true, default);
}

/// <summary>
/// Cascaded reference passed into Razor components hosted by <see cref="IModalService"/>,
/// allowing the component to close its modal with an optional result payload or cancel it.
/// </summary>
[Since("1.0.13")]
public sealed class TentoModalReference
{
    private readonly Action<ModalResult> _resolve;

    /// <summary>Gets the unique identifier of the hosted modal instance.</summary>
    public Guid Id { get; }

    internal TentoModalReference(Guid id, Action<ModalResult> resolve)
    {
        Id = id;
        _resolve = resolve;
    }

    /// <summary>Closes the modal as confirmed, optionally returning <paramref name="data"/> to the caller.</summary>
    /// <param name="data">Optional payload returned in <see cref="ModalResult.Data"/>.</param>
    public void Close(object? data = null) => _resolve(ModalResult.Ok(data));

    /// <summary>Cancels and dismisses the modal.</summary>
    public void Cancel() => _resolve(ModalResult.Cancel());
}

/// <summary>
/// Represents an active imperative modal instance tracked by <see cref="IModalService"/>.
/// </summary>
public class ModalInstance
{
    /// <summary>Gets the unique identifier of the modal instance.</summary>
    public Guid Id { get; } = Guid.NewGuid();
    /// <summary>Gets the configuration options for confirmation/alert modals.</summary>
    public ModalConfirmOptions Options { get; }
    /// <summary>Gets the completion source resolved when a confirmation/alert modal closes.</summary>
    public TaskCompletionSource<bool> Tcs { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Gets the hosted Razor component type when opened via <see cref="IModalService.ShowAsync{TComponent}(string, Dictionary{string, object?}?, ModalDialogOptions?)"/>.</summary>
    [Since("1.0.13")]
    public Type? ComponentType { get; }

    /// <summary>Gets the parameters passed to the hosted Razor component.</summary>
    [Since("1.0.13")]
    public Dictionary<string, object?>? ComponentParameters { get; }

    /// <summary>Gets the dialog options when hosting a custom Razor component.</summary>
    [Since("1.0.13")]
    public ModalDialogOptions? DialogOptions { get; }

    /// <summary>Gets the cascaded modal reference provided to hosted Razor components.</summary>
    [Since("1.0.13")]
    public TentoModalReference? Reference { get; internal set; }

    /// <summary>Gets the completion source resolved when a component-hosted modal closes.</summary>
    [Since("1.0.13")]
    public TaskCompletionSource<ModalResult> ResultTcs { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Gets a value indicating whether this modal hosts a custom Razor component.</summary>
    [Since("1.0.13")]
    public bool IsComponentModal => ComponentType is not null;

    /// <summary>
    /// Initializes a new confirmation/alert <see cref="ModalInstance"/> with the specified options.
    /// </summary>
    /// <param name="options">The modal configuration options.</param>
    public ModalInstance(ModalConfirmOptions options)
    {
        Options = options;
    }

    /// <summary>
    /// Initializes a new component-hosted <see cref="ModalInstance"/>.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="componentType">The Razor component type to render.</param>
    /// <param name="parameters">Optional parameters to pass to the component.</param>
    /// <param name="dialogOptions">Optional dialog presentation options.</param>
    [Since("1.0.13")]
    public ModalInstance(
        string title,
        Type componentType,
        Dictionary<string, object?>? parameters = null,
        ModalDialogOptions? dialogOptions = null)
    {
        ArgumentNullException.ThrowIfNull(componentType);
        DialogOptions = dialogOptions ?? new ModalDialogOptions();
        ComponentType = componentType;
        ComponentParameters = parameters;
        Options = new ModalConfirmOptions
        {
            Title = title,
            Width = DialogOptions.Width,
            MaskClosable = DialogOptions.MaskClosable,
            OkText = DialogOptions.OkText,
            CancelText = DialogOptions.CancelText
        };
    }
}

/// <summary>
/// Service for displaying imperative confirmation, alert, and custom Razor component modal dialogs.
/// </summary>
public interface IModalService
{
    /// <summary>Occurs when the active modal list changes.</summary>
    event Action? OnModalChanged;
    /// <summary>Gets the currently active modal instances.</summary>
    IReadOnlyList<ModalInstance> ActiveModals { get; }

    /// <summary>
    /// Opens a confirmation modal with custom options.
    /// </summary>
    /// <param name="options">The modal configuration options.</param>
    /// <returns>A task resolving to <c>true</c> if confirmed, or <c>false</c> if cancelled.</returns>
    Task<bool> ConfirmAsync(ModalConfirmOptions options);

    /// <summary>
    /// Opens a confirmation modal with a title, content, and modal type.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="content">The modal body text.</param>
    /// <param name="type">The modal severity type.</param>
    /// <returns>A task resolving to <c>true</c> if confirmed, or <c>false</c> if cancelled.</returns>
    Task<bool> ConfirmAsync(string title, string content, ModalType type = ModalType.Confirm);

    /// <summary>Opens an informational alert modal.</summary>
    Task InfoAsync(string title, string content);

    /// <summary>Opens a success alert modal.</summary>
    Task SuccessAsync(string title, string content);

    /// <summary>Opens a warning alert modal.</summary>
    Task WarningAsync(string title, string content);

    /// <summary>Opens an error alert modal.</summary>
    Task ErrorAsync(string title, string content);

    /// <summary>
    /// Opens a custom Razor component inside a modal dialog hosted by <see cref="ModalHost"/>.
    /// The hosted component receives a cascaded <see cref="TentoModalReference"/> to close or cancel the dialog.
    /// </summary>
    /// <typeparam name="TComponent">The Razor component type to render inside the modal.</typeparam>
    /// <param name="title">The modal header title.</param>
    /// <param name="parameters">Optional component parameter dictionary.</param>
    /// <param name="options">Optional dialog presentation options.</param>
    /// <returns>A task resolving to the <see cref="ModalResult"/> when the modal closes.</returns>
    [Since("1.0.13")]
    Task<ModalResult> ShowAsync<TComponent>(
        string title,
        Dictionary<string, object?>? parameters = null,
        ModalDialogOptions? options = null) where TComponent : IComponent
        => throw new NotSupportedException("ShowAsync<TComponent> is not implemented by this IModalService.");

    /// <summary>
    /// Opens a custom Razor component inside a modal dialog and returns a strongly-typed <see cref="ModalResult{TResult}"/>.
    /// </summary>
    /// <typeparam name="TComponent">The Razor component type to render inside the modal.</typeparam>
    /// <typeparam name="TResult">The expected result payload type.</typeparam>
    /// <param name="title">The modal header title.</param>
    /// <param name="parameters">Optional component parameter dictionary.</param>
    /// <param name="options">Optional dialog presentation options.</param>
    /// <returns>A task resolving to the typed <see cref="ModalResult{TResult}"/>.</returns>
    [Since("1.0.13")]
    async Task<ModalResult<TResult>> ShowAsync<TComponent, TResult>(
        string title,
        Dictionary<string, object?>? parameters = null,
        ModalDialogOptions? options = null) where TComponent : IComponent
    {
        var result = await ShowAsync<TComponent>(title, parameters, options);
        if (result.Cancelled)
            return ModalResult<TResult>.Cancel();

        return ModalResult<TResult>.Ok(result.Data is TResult typed ? typed : default);
    }

    /// <summary>
    /// Resolves and closes a confirmation/alert modal by its identifier.
    /// </summary>
    /// <param name="id">The modal instance identifier.</param>
    /// <param name="result">The dialog result (<c>true</c> for confirmed, <c>false</c> for cancelled).</param>
    void ResolveModal(Guid id, bool result)
    {
        var instance = ActiveModals.FirstOrDefault(m => m.Id == id);
        if (instance != null)
        {
            instance.Tcs.TrySetResult(result);
            instance.ResultTcs.TrySetResult(result ? ModalResult.Ok() : ModalResult.Cancel());
        }
    }

    /// <summary>
    /// Resolves and closes a component-hosted modal with a <see cref="ModalResult"/>.
    /// </summary>
    /// <param name="id">The modal instance identifier.</param>
    /// <param name="result">The dialog result.</param>
    [Since("1.0.13")]
    void ResolveModal(Guid id, ModalResult result) => ResolveModal(id, !result.Cancelled);

    /// <summary>
    /// Resolves and closes the specified modal instance.
    /// </summary>
    /// <param name="instance">The modal instance to resolve.</param>
    /// <param name="result">The dialog result (<c>true</c> for confirmed, <c>false</c> for cancelled).</param>
    void ResolveModal(ModalInstance instance, bool result) => ResolveModal(instance.Id, result);

    /// <summary>Dismisses all active modals with a cancelled/<c>false</c> result.</summary>
    void CloseAll();
}

/// <summary>
/// Default scoped implementation of <see cref="IModalService"/>.
/// </summary>
public class ModalService : IModalService
{
    private readonly System.Collections.Generic.List<ModalInstance> _activeModals = new();

    /// <inheritdoc />
    public event Action? OnModalChanged;
    /// <inheritdoc />
    public IReadOnlyList<ModalInstance> ActiveModals => _activeModals.AsReadOnly();

    /// <inheritdoc />
    public Task<bool> ConfirmAsync(ModalConfirmOptions options)
    {
        var instance = new ModalInstance(options);
        _activeModals.Add(instance);
        OnModalChanged?.Invoke();
        return instance.Tcs.Task;
    }

    /// <inheritdoc />
    public Task<bool> ConfirmAsync(string title, string content, ModalType type = ModalType.Confirm)
    {
        return ConfirmAsync(new ModalConfirmOptions
        {
            Title = title,
            Content = content,
            Type = type,
            OkType = ButtonType.Primary,
            OkDanger = (type == ModalType.Error || type == ModalType.Warning)
        });
    }

    /// <inheritdoc />
    public async Task InfoAsync(string title, string content) =>
        await ConfirmAsync(new ModalConfirmOptions { Title = title, Content = content, Type = ModalType.Info, CancelText = string.Empty });

    /// <inheritdoc />
    public async Task SuccessAsync(string title, string content) =>
        await ConfirmAsync(new ModalConfirmOptions { Title = title, Content = content, Type = ModalType.Success, CancelText = string.Empty });

    /// <inheritdoc />
    public async Task WarningAsync(string title, string content) =>
        await ConfirmAsync(new ModalConfirmOptions { Title = title, Content = content, Type = ModalType.Warning, CancelText = string.Empty, OkDanger = true });

    /// <inheritdoc />
    public async Task ErrorAsync(string title, string content) =>
        await ConfirmAsync(new ModalConfirmOptions { Title = title, Content = content, Type = ModalType.Error, CancelText = string.Empty, OkDanger = true });

    /// <inheritdoc />
    public Task<ModalResult> ShowAsync<TComponent>(
        string title,
        Dictionary<string, object?>? parameters = null,
        ModalDialogOptions? options = null) where TComponent : IComponent
    {
        var instance = new ModalInstance(title, typeof(TComponent), parameters, options);
        instance.Reference = new TentoModalReference(instance.Id, res => ResolveModal(instance.Id, res));
        _activeModals.Add(instance);
        OnModalChanged?.Invoke();
        return instance.ResultTcs.Task;
    }

    /// <inheritdoc />
    public async Task<ModalResult<TResult>> ShowAsync<TComponent, TResult>(
        string title,
        Dictionary<string, object?>? parameters = null,
        ModalDialogOptions? options = null) where TComponent : IComponent
    {
        var result = await ShowAsync<TComponent>(title, parameters, options);
        if (result.Cancelled)
            return ModalResult<TResult>.Cancel();

        return ModalResult<TResult>.Ok(result.Data is TResult typed ? typed : default);
    }

    /// <inheritdoc />
    public void ResolveModal(Guid id, bool result)
    {
        var instance = _activeModals.FirstOrDefault(m => m.Id == id);
        if (instance != null)
        {
            _activeModals.Remove(instance);
            instance.Tcs.TrySetResult(result);
            instance.ResultTcs.TrySetResult(result ? ModalResult.Ok() : ModalResult.Cancel());
            OnModalChanged?.Invoke();
        }
    }

    /// <inheritdoc />
    public void ResolveModal(Guid id, ModalResult result)
    {
        var instance = _activeModals.FirstOrDefault(m => m.Id == id);
        if (instance != null)
        {
            _activeModals.Remove(instance);
            instance.Tcs.TrySetResult(!result.Cancelled);
            instance.ResultTcs.TrySetResult(result);
            OnModalChanged?.Invoke();
        }
    }

    /// <inheritdoc />
    public void ResolveModal(ModalInstance instance, bool result) => ResolveModal(instance.Id, result);

    /// <inheritdoc />
    public void CloseAll()
    {
        foreach (var modal in _activeModals.ToList())
        {
            modal.Tcs.TrySetResult(false);
            modal.ResultTcs.TrySetResult(ModalResult.Cancel());
        }
        _activeModals.Clear();
        OnModalChanged?.Invoke();
    }
}
