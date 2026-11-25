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
/// Configuration options for opening an imperative modal via <see cref="IModalService"/>.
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
/// Represents an active imperative modal instance tracked by <see cref="IModalService"/>.
/// </summary>
public class ModalInstance
{
    /// <summary>Gets the unique identifier of the modal instance.</summary>
    public Guid Id { get; } = Guid.NewGuid();
    /// <summary>Gets the configuration options for the modal.</summary>
    public ModalConfirmOptions Options { get; }
    /// <summary>Gets the completion source resolved when the user confirms or cancels the modal.</summary>
    public TaskCompletionSource<bool> Tcs { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Initializes a new <see cref="ModalInstance"/> with the specified options.
    /// </summary>
    /// <param name="options">The modal configuration options.</param>
    public ModalInstance(ModalConfirmOptions options)
    {
        Options = options;
    }
}

/// <summary>
/// Service for displaying imperative confirmation and alert modal dialogs.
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

    /// <summary>
    /// Opens an informational alert modal.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="content">The modal body text.</param>
    /// <returns>A task that completes when the modal is dismissed.</returns>
    Task InfoAsync(string title, string content);

    /// <summary>
    /// Opens a success alert modal.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="content">The modal body text.</param>
    /// <returns>A task that completes when the modal is dismissed.</returns>
    Task SuccessAsync(string title, string content);

    /// <summary>
    /// Opens a warning alert modal.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="content">The modal body text.</param>
    /// <returns>A task that completes when the modal is dismissed.</returns>
    Task WarningAsync(string title, string content);

    /// <summary>
    /// Opens an error alert modal.
    /// </summary>
    /// <param name="title">The modal title.</param>
    /// <param name="content">The modal body text.</param>
    /// <returns>A task that completes when the modal is dismissed.</returns>
    Task ErrorAsync(string title, string content);

    /// <summary>
    /// Resolves and closes a modal by its identifier.
    /// </summary>
    /// <param name="id">The modal instance identifier.</param>
    /// <param name="result">The dialog result (<c>true</c> for confirmed, <c>false</c> for cancelled).</param>
    void ResolveModal(Guid id, bool result)
    {
        var instance = ActiveModals.FirstOrDefault(m => m.Id == id);
        if (instance != null)
        {
            instance.Tcs.TrySetResult(result);
        }
    }

    /// <summary>
    /// Resolves and closes the specified modal instance.
    /// </summary>
    /// <param name="instance">The modal instance to resolve.</param>
    /// <param name="result">The dialog result (<c>true</c> for confirmed, <c>false</c> for cancelled).</param>
    void ResolveModal(ModalInstance instance, bool result) => ResolveModal(instance.Id, result);

    /// <summary>
    /// Dismisses all active modals with a <c>false</c> result.
    /// </summary>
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
    public void ResolveModal(Guid id, bool result)
    {
        var instance = _activeModals.FirstOrDefault(m => m.Id == id);
        if (instance != null)
        {
            _activeModals.Remove(instance);
            instance.Tcs.TrySetResult(result);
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
        }
        _activeModals.Clear();
        OnModalChanged?.Invoke();
    }
}
