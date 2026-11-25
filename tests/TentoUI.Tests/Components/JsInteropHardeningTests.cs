using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using TentoUI.Docs.Components;
using TentoUI.Docs.Layout;
using TentoUI.Docs.Services;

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

    [Fact]
    public async Task Tour_ConcurrentInstances_IsolateTrackerHandles_AndNeverCallStopTracking()
    {
        var rect = new TourTargetRect { Left = 10, Top = 20, Width = 100, Height = 40, WindowWidth = 1024, WindowHeight = 768 };
        JSInterop.Setup<TourTargetRect?>("tentoTour.getTargetRect", _ => true).SetResult(rect);
        var stopTracking = JSInterop.SetupVoid("tentoTour.stopTracking", _ => true);
        stopTracking.SetVoidResult();

        var handle1 = JSInterop.SetupModule(inv =>
            inv.Identifier == "tentoTour.startTracking" &&
            inv.Arguments.Count > 0 &&
            Equals(inv.Arguments[0], "#tour-target-1"));
        var dispose1 = handle1.SetupVoid("dispose");
        dispose1.SetVoidResult();

        var handle2 = JSInterop.SetupModule(inv =>
            inv.Identifier == "tentoTour.startTracking" &&
            inv.Arguments.Count > 0 &&
            Equals(inv.Arguments[0], "#tour-target-2"));
        var dispose2 = handle2.SetupVoid("dispose");
        dispose2.SetVoidResult();

        var tour1 = RenderComponent<Tour>(p => p
            .Add(x => x.Open, true)
            .AddChildContent<TourStep>(s => s
                .Add(x => x.Title, "Step 1")
                .Add(x => x.TargetSelector, "#tour-target-1")));

        var tour2 = RenderComponent<Tour>(p => p
            .Add(x => x.Open, true)
            .AddChildContent<TourStep>(s => s
                .Add(x => x.Title, "Step 2")
                .Add(x => x.TargetSelector, "#tour-target-2")));

        // Dispose first tour only; second tour's handle must remain untouched.
        await ((IAsyncDisposable)tour1.Instance).DisposeAsync();

        dispose1.Invocations.Should().HaveCount(1);
        dispose2.Invocations.Should().BeEmpty();
        stopTracking.Invocations.Should().BeEmpty();

        await ((IAsyncDisposable)tour2.Instance).DisposeAsync();
        dispose2.Invocations.Should().HaveCount(1);
        stopTracking.Invocations.Should().BeEmpty();
    }

    [Fact]
    public void Tour_SteppingToEmptyTargetSelector_DisposesTrackerHandleAndClearsTargetRect()
    {
        var rect = new TourTargetRect { Left = 10, Top = 20, Width = 100, Height = 40, WindowWidth = 1024, WindowHeight = 768 };
        JSInterop.Setup<TourTargetRect?>("tentoTour.getTargetRect", _ => true).SetResult(rect);

        var handle = JSInterop.SetupModule(inv => inv.Identifier == "tentoTour.startTracking");
        var disposeCall = handle.SetupVoid("dispose");
        disposeCall.SetVoidResult();

        var cut = RenderComponent<Tour>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.Current, 0)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TourStep>(0);
                builder.AddAttribute(1, nameof(TourStep.Title), "Targeted");
                builder.AddAttribute(2, nameof(TourStep.TargetSelector), "#target-a");
                builder.CloseComponent();

                builder.OpenComponent<TourStep>(3);
                builder.AddAttribute(4, nameof(TourStep.Title), "Untargeted");
                builder.AddAttribute(5, nameof(TourStep.TargetSelector), string.Empty);
                builder.CloseComponent();
            }));

        cut.Markup.Should().Contain("fill-rule=\"evenodd\"");
        disposeCall.Invocations.Should().BeEmpty();

        // Step to untargeted step
        cut.SetParametersAndRender(p => p.Add(x => x.Current, 1));

        disposeCall.Invocations.Should().HaveCount(1);
        cut.Markup.Should().NotContain("fill-rule=\"evenodd\"");
    }

    [Fact]
    public async Task MainLayout_DisposeAsync_DisposesCommandPaletteHandle_EvenOnJSDisconnectedException()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<VersionService>();
        Services.AddTentoUI();

        var paletteHandle = JSInterop.SetupModule(inv => inv.Identifier == "tentoCommandPalette.registerCallback");
        var disposeCall = paletteHandle.SetupVoid("dispose");
        disposeCall.SetException(new JSDisconnectedException("Circuit disconnected"));

        var cut = RenderComponent<MainLayout>(p => p
            .Add(x => x.Body, (RenderFragment)(builder => builder.AddContent(0, "Body"))));

        var act = async () => await ((IAsyncDisposable)cut.Instance).DisposeAsync();
        await act.Should().NotThrowAsync();

        disposeCall.Invocations.Should().HaveCount(1);
    }

    [Fact]
    public async Task TableOfContents_RapidNavigationAndDisposal_CancelsPendingScansAndDisposesHandle()
    {
        var tocHandle = JSInterop.SetupModule(inv => inv.Identifier == "tentoToc.create");
        var scanCall = tocHandle.Setup<List<TableOfContents.TocItem>>("scan", _ => true);
        scanCall.SetResult(new List<TableOfContents.TocItem>
        {
            new("intro", "Introduction", "other")
        });
        var disposeCall = tocHandle.SetupVoid("dispose");
        disposeCall.SetVoidResult();

        var cut = RenderComponent<TableOfContents>();
        scanCall.Invocations.Should().HaveCount(1);

        var nav = Services.GetRequiredService<NavigationManager>();
        nav.NavigateTo("components/button");
        nav.NavigateTo("components/modal");

        // Dispose before the 120ms navigation debounce elapses
        await ((IAsyncDisposable)cut.Instance).DisposeAsync();

        // Allow any canceled delay tasks to settle without unhandled exceptions
        await Task.Delay(180);

        scanCall.Invocations.Should().HaveCount(1);
        disposeCall.Invocations.Should().HaveCount(1);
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
