namespace TentoUI;

/// <summary>Specifies the display status of a QR code.</summary>
public enum QRCodeStatus
{
    /// <summary>QR code is active and scannable.</summary>
    Active,
    /// <summary>QR code has expired and shows a refresh overlay.</summary>
    Expired,
    /// <summary>QR code is currently loading.</summary>
    Loading
}

/// <summary>Specifies the Reed-Solomon error correction level of a QR code.</summary>
public enum QRCodeErrorLevel
{
    /// <summary>Low (~7% recovery capacity).</summary>
    L,
    /// <summary>Medium (~15% recovery capacity).</summary>
    M,
    /// <summary>Quartile (~25% recovery capacity).</summary>
    Q,
    /// <summary>High (~30% recovery capacity).</summary>
    H
}
