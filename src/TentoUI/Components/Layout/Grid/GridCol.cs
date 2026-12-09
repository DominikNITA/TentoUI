namespace TentoUI;

/// <summary>
/// Collision-free alias for <see cref="Col"/> that avoids the HTML5 void-element <c>&lt;col&gt;</c>
/// Razor compiler warning/error (<c>RZ1042</c>) inside <c>@if</c> and <c>@foreach</c> blocks on .NET 10/11 SDKs.
/// </summary>
[Since("1.0.16")]
public class GridCol : Col
{
}

