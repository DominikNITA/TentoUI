namespace TentoUI;

/// <summary>
/// Specifies the upload lifecycle status of a file item.
/// </summary>
public enum UploadStatus
{
    /// <summary>The file is currently being uploaded.</summary>
    Uploading,
    /// <summary>The file upload completed successfully.</summary>
    Done,
    /// <summary>The file upload failed with an error.</summary>
    Error,
    /// <summary>The file has been removed from the upload list.</summary>
    Removed
}

/// <summary>
/// Represents a file item tracked by an Upload component.
/// </summary>
public class UploadFileItem
{
    /// <summary>Gets or sets the unique identifier for the file item.</summary>
    public string Uid { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>Gets or sets the file name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Gets or sets the file size in bytes.</summary>
    public long Size { get; set; }
    /// <summary>Gets or sets the MIME content type of the file.</summary>
    public string? ContentType { get; set; }
    /// <summary>Gets or sets the current upload status.</summary>
    public UploadStatus Status { get; set; } = UploadStatus.Done;
    /// <summary>Gets or sets the upload progress percentage (0 to 100).</summary>
    public int Percent { get; set; } = 100;
    /// <summary>Gets or sets the error message if the upload failed.</summary>
    public string? ErrorMessage { get; set; }
    /// <summary>Gets or sets the thumbnail URL for image previews.</summary>
    public string? ThumbUrl { get; set; }
}
