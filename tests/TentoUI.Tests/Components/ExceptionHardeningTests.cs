using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace TentoUI.Tests.Components;

public class ExceptionHardeningTests : TestContext
{
    [Fact]
    public void MessageService_CloseTwiceAndUpdateAfterClose_DoesNotThrowObjectDisposedException()
    {
        var service = new MessageService();
        var item = service.Info("Saving...", durationSeconds: 5);

        Action act = () =>
        {
            item.Close();
            item.Close();
            item.Update("Updated after close", MessageType.Success, 2);
        };

        act.Should().NotThrow();
        service.Messages.Should().BeEmpty();
    }

    [Fact]
    public void NotificationService_CloseTwice_DoesNotThrowObjectDisposedException()
    {
        var service = new NotificationService();
        var item = service.Success("Done", "Operation finished", duration: 5);

        Action act = () =>
        {
            item.Close();
            item.Close();
        };

        act.Should().NotThrow();
        service.Notifications.Should().BeEmpty();
    }

    [Fact]
    public async Task TentoConfigProvider_SyncBodyTheme_InvokesSyncAndHandlesTeardownGracefully()
    {
        var plannedSync = JSInterop.SetupVoid("tentoTheme.sync", _ => true);
        plannedSync.SetVoidResult();

        var cut = RenderComponent<TentoConfigProvider>(p => p
            .Add(x => x.SyncBodyTheme, true)
            .Add(x => x.DarkMode, true)
            .AddChildContent("<div>Content</div>"));

        plannedSync.Invocations.Should().HaveCount(1);

        // Simulate circuit disconnect during subsequent theme sync and disposal
        JSInterop.SetupVoid("tentoTheme.sync", _ => true)
            .SetException(new JSDisconnectedException("Circuit disconnected"));

        var act = async () =>
        {
            cut.SetParametersAndRender(p => p.Add(x => x.DarkMode, false));
            await ((IAsyncDisposable)cut.Instance).DisposeAsync();
        };

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task Text_Copyable_FiresOnCopyOnSuccess_AndDoesNotSetCopiedOrFireOnCopyOnFailure()
    {
        var copiedValues = new List<string>();
        var plannedCopy = JSInterop.Setup<bool>("tentoClipboard.copy", _ => true);
        plannedCopy.SetResult(true);

        var successCut = RenderComponent<Text>(p => p
            .Add(x => x.Copyable, true)
            .Add(x => x.CopyText, "hello-text")
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, v => copiedValues.Add(v)))
            .AddChildContent("Hello"));

        successCut.Find("button.tento-typography-copy-btn").Click();

        copiedValues.Should().ContainSingle().Which.Should().Be("hello-text");
        successCut.Find("button.tento-typography-copy-btn").GetAttribute("aria-label").Should().Be("Copied");
        await ((IAsyncDisposable)successCut.Instance).DisposeAsync();

        // Failure case: direct call throws JSException and module import also fails
        var failedValues = new List<string>();
        JSInterop.Setup<bool>("tentoClipboard.copy", _ => true)
            .SetException(new JSException("Clipboard permission denied"));
        JSInterop.SetupModule(TentoJsModule.DefaultModulePath)
            .Setup<bool>("tentoClipboard.copy", _ => true)
            .SetException(new JSException("Clipboard permission denied"));

        var failCut = RenderComponent<Text>(p => p
            .Add(x => x.Copyable, true)
            .Add(x => x.CopyText, "blocked-text")
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, v => failedValues.Add(v)))
            .AddChildContent("Blocked"));

        Action failAct = () => failCut.Find("button.tento-typography-copy-btn").Click();
        failAct.Should().NotThrow();
        failedValues.Should().BeEmpty();
        failCut.Find("button.tento-typography-copy-btn").GetAttribute("aria-label").Should().Be("Copy text");
        await ((IAsyncDisposable)failCut.Instance).DisposeAsync();
    }

    [Fact]
    public async Task Paragraph_Copyable_FiresOnCopyOnSuccess_AndDoesNotSetCopiedOrFireOnCopyOnFailure()
    {
        var copiedValues = new List<string>();
        var plannedCopy = JSInterop.Setup<bool>("tentoClipboard.copy", _ => true);
        plannedCopy.SetResult(true);

        var successCut = RenderComponent<Paragraph>(p => p
            .Add(x => x.Copyable, true)
            .Add(x => x.CopyText, "hello-paragraph")
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, v => copiedValues.Add(v)))
            .AddChildContent("Paragraph content"));

        successCut.Find("button.tento-typography-copy-btn").Click();

        copiedValues.Should().ContainSingle().Which.Should().Be("hello-paragraph");
        successCut.Find("button.tento-typography-copy-btn").GetAttribute("aria-label").Should().Be("Copied");
        await ((IAsyncDisposable)successCut.Instance).DisposeAsync();

        // Failure case: direct call throws JSException and module import also fails
        var failedValues = new List<string>();
        JSInterop.Setup<bool>("tentoClipboard.copy", _ => true)
            .SetException(new JSException("Clipboard permission denied"));
        JSInterop.SetupModule(TentoJsModule.DefaultModulePath)
            .Setup<bool>("tentoClipboard.copy", _ => true)
            .SetException(new JSException("Clipboard permission denied"));

        var failCut = RenderComponent<Paragraph>(p => p
            .Add(x => x.Copyable, true)
            .Add(x => x.CopyText, "blocked-paragraph")
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, v => failedValues.Add(v)))
            .AddChildContent("Blocked paragraph"));

        Action failAct = () => failCut.Find("button.tento-typography-copy-btn").Click();
        failAct.Should().NotThrow();
        failedValues.Should().BeEmpty();
        failCut.Find("button.tento-typography-copy-btn").GetAttribute("aria-label").Should().Be("Copy paragraph");
        await ((IAsyncDisposable)failCut.Instance).DisposeAsync();
    }

    [Fact]
    public void FileDropzone_ZeroByteImage_SkipsThumbnailAndAddsToQueueCleanly()
    {
        var uploaded = new List<UploadFileItem>();
        var cut = RenderComponent<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        var inputFile = cut.FindComponent<InputFile>();
        inputFile.UploadFiles(InputFileContent.CreateFromText(string.Empty, "empty.png", contentType: "image/png"));

        uploaded.Should().ContainSingle();
        uploaded[0].Name.Should().Be("empty.png");
        uploaded[0].Size.Should().Be(0);
        uploaded[0].ThumbUrl.Should().BeNull();
        uploaded[0].Status.Should().Be(UploadStatus.Done);
    }
}
