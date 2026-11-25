namespace TentoUI;

/// <summary>Specifies the horizontal alignment of a chat message bubble.</summary>
[Since("1.0.0")]
public enum ChatPlacement
{
    /// <summary>Aligns the message bubble to the start edge.</summary>
    Start,
    /// <summary>Aligns the message bubble to the end edge.</summary>
    End
}

/// <summary>Specifies the user feedback state on a chat message.</summary>
[Since("1.0.0")]
public enum ChatFeedback
{
    /// <summary>No feedback selected.</summary>
    None,
    /// <summary>Positive feedback.</summary>
    Like,
    /// <summary>Negative feedback.</summary>
    Dislike
}
