using Microsoft.AspNetCore.Components.Forms;

namespace TentoUI.Tests;

public class FileDropzoneTests : BunitContext
{
    private sealed class StubBrowserFile : IBrowserFile
    {
        private readonly byte[] _payload;
        private readonly Func<long, CancellationToken, Stream>? _openStreamOverride;

        public StubBrowserFile(
            string name,
            long size,
            string contentType = "image/png",
            byte[]? payload = null,
            Func<long, CancellationToken, Stream>? openStreamOverride = null)
        {
            Name = name;
            Size = size;
            ContentType = contentType;
            _payload = payload ?? [];
            _openStreamOverride = openStreamOverride;
            LastModified = DateTimeOffset.UtcNow;
        }

        public string Name { get; }
        public DateTimeOffset LastModified { get; }
        public long Size { get; }
        public string ContentType { get; }

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_openStreamOverride is not null)
            {
                return _openStreamOverride(maxAllowedSize, cancellationToken);
            }

            var actualSize = _payload.Length > 0 ? _payload.Length : Size;
            if (actualSize > maxAllowedSize)
            {
                throw new IOException($"Supplied file with size {actualSize} bytes exceeds the maximum of {maxAllowedSize} bytes.");
            }

            return new MemoryStream(_payload, writable: false);
        }
    }

    [Fact]
    public async Task FileDropzone_ImageFile_AddsItemAndPopulatesThumbnail()
    {
        var uploaded = new List<UploadFileItem>();
        var resizedBytes = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = (file, format, width, height) =>
            ValueTask.FromResult<IBrowserFile>(new StubBrowserFile(file.Name, resizedBytes.Length, format, resizedBytes));

        var sourceFile = new StubBrowserFile("photo.png", 1024, "image/png", new byte[1024]);
        var inputFile = cut.FindComponent<InputFile>();

        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs([sourceFile])));

        cut.WaitForAssertion(() =>
        {
            uploaded.Should().ContainSingle();
            uploaded[0].Status.Should().Be(UploadStatus.Done);
            uploaded[0].ThumbUrl.Should().Be($"data:image/png;base64,{Convert.ToBase64String(resizedBytes)}");
        });
    }

    [Fact]
    public async Task FileDropzone_OversizedFile_MarksErrorWithoutGeneratingThumbnail()
    {
        var uploaded = new List<UploadFileItem>();
        var resizerCalled = false;

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.MaxFileSize, 1024)
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = (file, format, width, height) =>
        {
            resizerCalled = true;
            return ValueTask.FromResult(file);
        };

        var oversizedFile = new StubBrowserFile("huge.png", 2048, "image/png", new byte[2048]);
        var inputFile = cut.FindComponent<InputFile>();

        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs([oversizedFile])));

        uploaded.Should().ContainSingle();
        uploaded[0].Status.Should().Be(UploadStatus.Error);
        uploaded[0].ThumbUrl.Should().BeNull();
        uploaded[0].ErrorMessage.Should().Contain("exceeds");
        resizerCalled.Should().BeFalse();
    }

    [Fact]
    public async Task FileDropzone_SixConcurrentImages_CapsConcurrencyAtTwo()
    {
        var uploaded = new List<UploadFileItem>();
        var resizedBytes = new byte[] { 1, 2, 3, 4 };
        var activeCount = 0;
        var maxConcurrent = 0;
        var completedCount = 0;

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = async (file, format, width, height) =>
        {
            var current = Interlocked.Increment(ref activeCount);
            int snapshot;
            do
            {
                snapshot = Volatile.Read(ref maxConcurrent);
                if (current <= snapshot) break;
            }
            while (Interlocked.CompareExchange(ref maxConcurrent, current, snapshot) != snapshot);

            try
            {
                await Task.Delay(30);
                return new StubBrowserFile(file.Name, resizedBytes.Length, format, resizedBytes);
            }
            finally
            {
                Interlocked.Decrement(ref activeCount);
                Interlocked.Increment(ref completedCount);
            }
        };

        var files = Enumerable.Range(1, 6)
            .Select(i => (IBrowserFile)new StubBrowserFile($"img-{i}.png", 512, "image/png", new byte[512]))
            .ToArray();

        var inputFile = cut.FindComponent<InputFile>();
        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));

        // Files are registered immediately before all thumbnails finish.
        uploaded.Should().HaveCount(6);

        cut.WaitForAssertion(() =>
        {
            Volatile.Read(ref completedCount).Should().Be(6);
            uploaded.Should().OnlyContain(item => item.ThumbUrl != null);
        });

        maxConcurrent.Should().BeLessOrEqualTo(2);
        maxConcurrent.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task FileDropzone_ResizedStreamExceeding512KB_GracefullyRejectsThumbnail()
    {
        var uploaded = new List<UploadFileItem>();
        var oversizedResizedPayload = new byte[(512 * 1024) + 1];
        long? observedMaxAllowedSize = null;

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = (file, format, width, height) =>
            ValueTask.FromResult<IBrowserFile>(new StubBrowserFile(
                file.Name,
                oversizedResizedPayload.Length,
                format,
                oversizedResizedPayload,
                (maxAllowedSize, ct) =>
                {
                    observedMaxAllowedSize = maxAllowedSize;
                    if (oversizedResizedPayload.Length > maxAllowedSize)
                    {
                        throw new IOException($"Resized stream size {oversizedResizedPayload.Length} exceeds {maxAllowedSize}.");
                    }

                    return new MemoryStream(oversizedResizedPayload, writable: false);
                }));

        var sourceFile = new StubBrowserFile("large-thumb.png", 2048, "image/png", new byte[2048]);
        var inputFile = cut.FindComponent<InputFile>();

        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs([sourceFile])));

        cut.WaitForAssertion(() =>
        {
            observedMaxAllowedSize.Should().Be(512 * 1024);
        });

        uploaded.Should().ContainSingle();
        uploaded[0].Status.Should().Be(UploadStatus.Done);
        uploaded[0].ThumbUrl.Should().BeNull();
    }

    [Fact]
    public async Task FileDropzone_ClearAllWhileThumbnailsInFlight_CancelsCleanlyWithoutThrowing()
    {
        var uploaded = new List<UploadFileItem>();
        var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseResizer = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var resizedBytes = new byte[] { 1, 2, 3 };

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = async (file, format, width, height) =>
        {
            firstStarted.TrySetResult();
            await releaseResizer.Task;
            return new StubBrowserFile(file.Name, resizedBytes.Length, format, resizedBytes);
        };

        var files = Enumerable.Range(1, 4)
            .Select(i => (IBrowserFile)new StubBrowserFile($"clear-{i}.png", 256, "image/png", new byte[256]))
            .ToArray();

        var inputFile = cut.FindComponent<InputFile>();
        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));

        await firstStarted.Task;

        var removeAllButton = cut.FindAll("button").First(b => b.TextContent.Contains("Remove all"));
        await cut.InvokeAsync(() => removeAllButton.Click());

        uploaded.Should().BeEmpty();

        releaseResizer.TrySetResult();
        await Task.Delay(50);

        uploaded.Should().BeEmpty();
    }

    [Fact]
    public async Task FileDropzone_DisposeWhileThumbnailsInFlight_CancelsCleanlyWithoutObjectDisposedException()
    {
        var uploaded = new List<UploadFileItem>();
        var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseResizer = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var resizedBytes = new byte[] { 1, 2, 3 };

        var cut = Render<FileDropzone>(p => p
            .Add(x => x.Files, uploaded));

        cut.Instance.ImageResizer = async (file, format, width, height) =>
        {
            firstStarted.TrySetResult();
            await releaseResizer.Task;
            return new StubBrowserFile(file.Name, resizedBytes.Length, format, resizedBytes);
        };

        var files = Enumerable.Range(1, 4)
            .Select(i => (IBrowserFile)new StubBrowserFile($"dispose-{i}.png", 256, "image/png", new byte[256]))
            .ToArray();

        var inputFile = cut.FindComponent<InputFile>();
        await cut.InvokeAsync(() => inputFile.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));

        await firstStarted.Task;

        Func<Task> disposeAct = async () => await cut.Instance.DisposeAsync();
        await disposeAct.Should().NotThrowAsync();

        releaseResizer.TrySetResult();
        await Task.Delay(50);

        uploaded.Should().OnlyContain(item => item.ThumbUrl == null);
    }
}
