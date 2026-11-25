using Microsoft.JSInterop;

namespace TentoUI.Tests.Components;

public class JsInteropHardeningTests : TestContext
{
    [Fact]
    public async Task TentoJsModule_InvokeVoidAsync_TriesDirectJSRuntimeFirst()
    {
        var planned = JSInterop.SetupVoid("tentoModal.open", _ => true);
        planned.SetVoidResult();
        await using var module = new TentoJsModule(JSInterop.JSRuntime);

        await module.InvokeVoidAsync("tentoModal.open", "arg1");

        planned.Invocations.Should().HaveCount(1);
    }

    [Fact]
    public async Task TentoJsModule_InvokeVoidAsync_FallsBackToLazyImportOnJSException_AndReusesModule()
    {
        JSInterop.SetupVoid("tentoModal.open", _ => true)
            .SetException(new JSException("tentoModal is not defined"));

        var moduleInterop = JSInterop.SetupModule(TentoJsModule.DefaultModulePath);
        var moduleOpen = moduleInterop.SetupVoid("tentoModal.open", _ => true);
        moduleOpen.SetVoidResult();
        moduleOpen.SetVoidResult();
        var moduleClose = moduleInterop.SetupVoid("tentoModal.close", _ => true);
        moduleClose.SetVoidResult();

        await using var module = new TentoJsModule(JSInterop.JSRuntime);

        await module.InvokeVoidAsync("tentoModal.open", "arg1");
        await module.InvokeVoidAsync("tentoModal.close", "arg1");

        moduleOpen.Invocations.Should().HaveCount(1);
        moduleClose.Invocations.Should().HaveCount(1);
        JSInterop.Invocations.Count(i => i.Identifier == "import").Should().Be(1);
    }

    [Theory]
    [InlineData(typeof(JSDisconnectedException))]
    [InlineData(typeof(TaskCanceledException))]
    [InlineData(typeof(OperationCanceledException))]
    [InlineData(typeof(ObjectDisposedException))]
    public async Task TentoJsModule_DisposeAsync_CatchesExpectedTeardownExceptions(Type exceptionType)
    {
        Exception teardownException = exceptionType switch
        {
            _ when exceptionType == typeof(JSDisconnectedException) => new JSDisconnectedException("Circuit disconnected"),
            _ when exceptionType == typeof(TaskCanceledException) => new TaskCanceledException("Task canceled"),
            _ when exceptionType == typeof(OperationCanceledException) => new OperationCanceledException("Operation canceled"),
            _ when exceptionType == typeof(ObjectDisposedException) => new ObjectDisposedException("IJSObjectReference"),
            _ => throw new ArgumentOutOfRangeException(nameof(exceptionType))
        };

        var fakeRuntime = new ThrowingImportJsRuntime(teardownException);
        var module = new TentoJsModule(fakeRuntime);

        // Trigger lazy import so _module is populated
        await module.InvokeVoidAsync("tentoModal.open");

        var act = async () => await module.DisposeAsync();
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task Modal_UnopenedDisposal_DoesNotInvokeClose_OpenedDisposal_InvokesCloseOnce()
    {
        var plannedOpen = JSInterop.SetupVoid("tentoModal.open", _ => true);
        plannedOpen.SetVoidResult();
        var plannedClose = JSInterop.SetupVoid("tentoModal.close", _ => true);
        plannedClose.SetVoidResult();

        var unopened = RenderComponent<Modal>(p => p
            .Add(x => x.Visible, false)
            .Add(x => x.Title, "Unopened"));

        await ((IAsyncDisposable)unopened.Instance).DisposeAsync();
        plannedOpen.Invocations.Should().BeEmpty();
        plannedClose.Invocations.Should().BeEmpty();

        var opened = RenderComponent<Modal>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Opened"));

        plannedOpen.Invocations.Should().HaveCount(1);

        await ((IAsyncDisposable)opened.Instance).DisposeAsync();
        plannedClose.Invocations.Should().HaveCount(1);
    }

    [Fact]
    public void Modal_Open_FallsBackToEsModuleWhenDirectCallThrowsJSException()
    {
        JSInterop.SetupVoid("tentoModal.open", _ => true)
            .SetException(new JSException("tentoModal is not defined"));

        var moduleInterop = JSInterop.SetupModule(TentoJsModule.DefaultModulePath);
        var moduleOpen = moduleInterop.SetupVoid("tentoModal.open", _ => true);
        moduleOpen.SetVoidResult();

        RenderComponent<Modal>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Module Fallback Modal"));

        moduleOpen.Invocations.Should().HaveCount(1);
    }

    private sealed class ThrowingImportJsRuntime(Exception disposeException) : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        {
            if (identifier == "import")
            {
                return ValueTask.FromResult((TValue)(object)new ThrowingDisposeJsObjectReference(disposeException));
            }

            throw new JSException("Global not loaded");
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => InvokeAsync<TValue>(identifier, args);
    }

    private sealed class ThrowingDisposeJsObjectReference(Exception disposeException) : IJSObjectReference
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);

        public ValueTask DisposeAsync() => ValueTask.FromException(disposeException);
    }
}
