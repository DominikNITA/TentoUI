using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace TentoUI.Extensibility;

/// <summary>
/// Shared lazy ES-module loader and safe JSInterop teardown wrapper for TentoUI components.
/// Tries direct <see cref="IJSRuntime"/> invocation first (preserving classic script tag and bUnit
/// <c>SetupVoid</c> compatibility), and lazily imports the ES module on <see cref="JSException"/>.
/// </summary>
public sealed class TentoJsModule : IAsyncDisposable
{
    /// <summary>Default JavaScript module path served from the TentoUI static web assets.</summary>
    public const string DefaultModulePath = "./_content/TentoUI/tentoui.js";

    private readonly IJSRuntime _jsRuntime;
    private readonly string _modulePath;
    private readonly ILogger? _logger;
    private IJSObjectReference? _module;

    /// <summary>
    /// Initializes a new <see cref="TentoJsModule"/> wrapper around <see cref="IJSRuntime"/>.
    /// </summary>
    /// <param name="jsRuntime">The Blazor JS runtime.</param>
    /// <param name="modulePath">The ES module path to import lazily on fallback.</param>
    /// <param name="logger">Optional logger for suppressed teardown or JS errors.</param>
    public TentoJsModule(IJSRuntime jsRuntime, string modulePath = DefaultModulePath, ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(jsRuntime);
        _jsRuntime = jsRuntime;
        _modulePath = modulePath;
        _logger = logger;
    }

    /// <summary>
    /// Invokes a void JavaScript function safely, ignoring expected teardown exceptions.
    /// </summary>
    /// <param name="identifier">The JavaScript function identifier.</param>
    /// <param name="args">Arguments passed to the JavaScript function.</param>
    /// <returns>A <see cref="ValueTask"/> representing the asynchronous invocation.</returns>
    public ValueTask InvokeVoidAsync(string identifier, params object?[] args)
        => InvokeCoreAsync<object?>(identifier, isVoid: true, args).AsValueTaskVoid();

    /// <summary>
    /// Invokes a JavaScript function returning <typeparamref name="TValue"/> safely, ignoring expected teardown exceptions.
    /// </summary>
    /// <typeparam name="TValue">The expected return type.</typeparam>
    /// <param name="identifier">The JavaScript function identifier.</param>
    /// <param name="args">Arguments passed to the JavaScript function.</param>
    /// <returns>A <see cref="ValueTask{TResult}"/> containing the result or default on teardown.</returns>
    public ValueTask<TValue?> InvokeAsync<TValue>(string identifier, params object?[] args)
        => InvokeCoreAsync<TValue>(identifier, isVoid: false, args);

    /// <summary>
    /// Determines whether an exception represents an expected circuit, cancellation, or test teardown failure.
    /// </summary>
    /// <param name="ex">The exception to inspect.</param>
    /// <returns><c>true</c> if the exception is an expected teardown exception; otherwise, <c>false</c>.</returns>
    public static bool IsExpectedTeardownException(Exception ex) =>
        ex is JSDisconnectedException
            or TaskCanceledException
            or OperationCanceledException
            or ObjectDisposedException
            or InvalidOperationException
        || ex.GetType().FullName == "Bunit.JSRuntimeUnhandledInvocationException";

    private async ValueTask<TValue?> InvokeCoreAsync<TValue>(string identifier, bool isVoid, object?[] args)
    {
        try
        {
            if (_module is null)
            {
                try
                {
                    if (isVoid)
                    {
                        await _jsRuntime.InvokeVoidAsync(identifier, args);
                        return default;
                    }

                    return await _jsRuntime.InvokeAsync<TValue>(identifier, args);
                }
                catch (JSException)
                {
                    _module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", _modulePath);
                }
            }

            if (isVoid)
            {
                await _module.InvokeVoidAsync(identifier, args);
                return default;
            }

            return await _module.InvokeAsync<TValue>(identifier, args);
        }
        catch (Exception ex) when (IsExpectedTeardownException(ex))
        {
            _logger?.LogDebug(ex, "Ignored expected JS interop teardown exception for {Identifier}", identifier);
            return default;
        }
        catch (JSException ex)
        {
            _logger?.LogWarning(ex, "JS interop call {Identifier} failed", identifier);
            return default;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync();
        }
        catch (Exception ex) when (IsExpectedTeardownException(ex))
        {
            _logger?.LogDebug(ex, "Ignored expected JS module disposal exception for {ModulePath}", _modulePath);
        }
        finally
        {
            _module = null;
        }
    }
}

internal static class ValueTaskExtensions
{
    public static async ValueTask AsValueTaskVoid<T>(this ValueTask<T> task)
    {
        await task;
    }
}
