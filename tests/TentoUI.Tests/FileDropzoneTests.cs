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
}
