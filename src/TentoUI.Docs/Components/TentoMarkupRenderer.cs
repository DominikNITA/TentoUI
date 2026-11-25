using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using TentoUI;

namespace TentoUI.Docs.Components;

/// <summary>
/// Universal dynamic markup renderer for TentoUI interactive live demos.
/// Delegates AST parsing to <see cref="MarkupParser"/>, component/parameter resolution and coercion
/// to <see cref="MarkupComponentRegistry"/>, and sample fallbacks to <see cref="MarkupDemoDefaults"/>.
/// </summary>
public class TentoMarkupRenderer : ComponentBase
{
    [Inject] private IServiceProvider ServiceProvider { get; set; } = default!;

    private IMessageService? MessageService => ServiceProvider.GetService(typeof(IMessageService)) as IMessageService;
    private INotificationService? NotificationService => ServiceProvider.GetService(typeof(INotificationService)) as INotificationService;
    private IModalService? ModalService => ServiceProvider.GetService(typeof(IModalService)) as IModalService;

    [Parameter] public string? Markup { get; set; }
    [Parameter] public RenderFragment? Fallback { get; set; }

    public string? ParseError { get; private set; }

    private bool _overlayOpen;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(Markup))
        {
            Fallback?.Invoke(builder);
            return;
        }

        try
        {
            ParseError = null;
            var nodes = MarkupParser.ParseNodes(Markup);
            if (nodes.Count == 0)
            {
                Fallback?.Invoke(builder);
                return;
            }

            var seq = 0;

            // 1. Check if there is an interactive Drawer, Modal, CommandPalette, or Tour that lacks an opening trigger button
            var hasOverlay = nodes.Any(n => n.TagName.Equals("Drawer", StringComparison.OrdinalIgnoreCase) ||
                                           n.TagName.Equals("Modal", StringComparison.OrdinalIgnoreCase) ||
                                           n.TagName.Equals("CommandPalette", StringComparison.OrdinalIgnoreCase) ||
                                           n.TagName.Equals("Tour", StringComparison.OrdinalIgnoreCase));
            var hasButtonTrigger = nodes.Any(n => n.TagName.Equals("Button", StringComparison.OrdinalIgnoreCase));

            if (hasOverlay && !hasButtonTrigger && !_overlayOpen)
            {
                builder.OpenComponent<Button>(seq++);
                builder.AddAttribute(seq++, "Type", ButtonType.Primary);
                builder.AddAttribute(seq++, "OnClick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
                {
                    _overlayOpen = true;
                    StateHasChanged();
                }));
                builder.AddAttribute(seq++, "ChildContent", (RenderFragment)(b => b.AddContent(0, "Open Panel")));
                builder.CloseComponent();
            }

            // 2. Standalone Popover, Tooltip, or Dropdown root: provide generous spacing and centering so floating overlays never clip
            var isFloatingRoot = nodes.Count == 1 &&
                (nodes[0].TagName.Equals("Popover", StringComparison.OrdinalIgnoreCase) ||
                 nodes[0].TagName.Equals("Tooltip", StringComparison.OrdinalIgnoreCase) ||
                 nodes[0].TagName.Equals("Dropdown", StringComparison.OrdinalIgnoreCase));

            if (isFloatingRoot)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "py-14 flex items-center justify-center w-full min-h-[140px] relative overflow-visible");
                RenderNode(nodes[0], builder, ref seq);
                builder.CloseElement();
                return;
            }

            // 3. If all top-level elements are inline widgets (e.g. multiple Buttons, Tags, Badges), wrap in a flex row
            var needsFlexWrap = nodes.Count > 1 && nodes.All(n => MarkupParser.IsInlineTag(n.TagName));
            if (needsFlexWrap)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "flex flex-wrap items-center gap-3 w-full");
                foreach (var node in nodes)
                {
                    RenderNode(node, builder, ref seq);
                }
                builder.CloseElement();
            }
            else
            {
                foreach (var node in nodes)
                {
                    RenderNode(node, builder, ref seq);
                }
            }
        }
        catch (Exception ex)
        {
            ParseError = ex.Message;
            Fallback?.Invoke(builder);
        }
    }

    private void RenderNode(MarkupNode node, RenderTreeBuilder builder, ref int seq)
    {
        // 1. Plain text node
        if (string.IsNullOrEmpty(node.TagName))
        {
            if (!string.IsNullOrEmpty(node.TextContent))
            {
                builder.AddContent(seq++, node.TextContent);
            }
            return;
        }

        var tag = node.TagName;

        // 2. Check if tag matches a TentoUI component
        if (MarkupComponentRegistry.TryResolveComponent(tag, out var compType) && compType != null)
        {
            RenderDynamicComponent(compType, node, builder, ref seq);
            return;
        }

        // 3. Otherwise render as HTML element (div, span, p, h1, etc.)
        builder.OpenElement(seq++, tag.ToLowerInvariant());
        foreach (var (k, v) in node.Attributes)
        {
            builder.AddAttribute(seq++, k.ToLowerInvariant(), v);
        }

        if (!string.IsNullOrEmpty(node.TextContent))
        {
            builder.AddContent(seq++, node.TextContent);
        }

        foreach (var child in node.Children)
        {
            RenderNode(child, builder, ref seq);
        }

        builder.CloseElement();
    }

    private void RenderDynamicComponent(Type compType, MarkupNode node, RenderTreeBuilder builder, ref int seq)
    {
        builder.OpenComponent(seq++, compType);

        var paramProps = MarkupComponentRegistry.GetParameterProperties(compType);

        // Identify child elements that represent named RenderFragment parameters (like <Prefix>, <Suffix>, <Icon>, etc.)
        var namedFragments = new HashSet<MarkupNode>();
        foreach (var child in node.Children)
        {
            if (!string.IsNullOrEmpty(child.TagName) &&
                paramProps.TryGetValue(child.TagName, out var rfProp) &&
                rfProp.PropertyType == typeof(RenderFragment))
            {
                namedFragments.Add(child);
                var targetChild = child;
                builder.AddAttribute(seq++, rfProp.Name, (RenderFragment)(rfBuilder =>
                {
                    var rfSeq = 0;
                    foreach (var inner in targetChild.Children)
                    {
                        RenderNode(inner, rfBuilder, ref rfSeq);
                    }
                }));
            }
        }

        // Bind attributes
        foreach (var (attrKey, rawVal) in node.Attributes)
        {
            // Skip Razor type arguments (e.g. TValue, TItem)
            if (attrKey.Equals("TValue", StringComparison.OrdinalIgnoreCase) ||
                attrKey.Equals("TItem", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (paramProps.TryGetValue(attrKey, out var prop))
            {
                if (prop.PropertyType == typeof(EventCallback<MouseEventArgs>))
                {
                    var cb = CreateMouseCallback(rawVal);
                    if (cb.HasDelegate)
                    {
                        builder.AddAttribute(seq++, prop.Name, cb);
                        continue;
                    }
                }
                else if (prop.PropertyType == typeof(EventCallback))
                {
                    var cb = CreateSimpleCallback(rawVal);
                    if (cb.HasDelegate)
                    {
                        builder.AddAttribute(seq++, prop.Name, cb);
                        continue;
                    }
                }

                try
                {
                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    if (targetType == typeof(RenderFragment))
                    {
                        builder.AddAttribute(seq++, prop.Name, (RenderFragment)(rf => rf.AddContent(0, rawVal)));
                    }
                    else if (MarkupComponentRegistry.TryCoerceAttributeValue(prop.PropertyType, rawVal, out var coercedVal))
                    {
                        builder.AddAttribute(seq++, prop.Name, coercedVal);
                    }
                }
                catch
                {
                    // Ignore conversion exceptions
                }
            }
        }

        // Apply special sensible defaults for generic or dynamic components
        MarkupDemoDefaults.ApplyDefaults(
            compType,
            node,
            builder,
            ref seq,
            callbackReceiver: this,
            getOverlayOpen: () => _overlayOpen,
            setOverlayOpen: val =>
            {
                _overlayOpen = val;
                StateHasChanged();
            },
            notifyStateChanged: StateHasChanged,
            messageService: MessageService);

        // Bind ChildContent
        var contentChildren = node.Children.Where(c => !namedFragments.Contains(c)).ToList();
        if (paramProps.ContainsKey("ChildContent"))
        {
            if (contentChildren.Count > 0)
            {
                builder.AddAttribute(seq++, "ChildContent", (RenderFragment)(childBuilder =>
                {
                    var childSeq = 0;
                    foreach (var child in contentChildren)
                    {
                        RenderNode(child, childBuilder, ref childSeq);
                    }
                }));
            }
            else if (!string.IsNullOrEmpty(node.TextContent))
            {
                builder.AddAttribute(seq++, "ChildContent", (RenderFragment)(childBuilder =>
                {
                    childBuilder.AddContent(0, node.TextContent);
                }));
            }
        }

        builder.CloseComponent();
    }

    private EventCallback<MouseEventArgs> CreateMouseCallback(string rawVal)
    {
        var action = ResolveAction(rawVal);
        return EventCallback.Factory.Create<MouseEventArgs>(this, action);
    }

    private EventCallback CreateSimpleCallback(string rawVal)
    {
        var action = ResolveAction(rawVal);
        return EventCallback.Factory.Create(this, action);
    }

    private Action ResolveAction(string rawVal)
    {
        if (string.IsNullOrWhiteSpace(rawVal))
        {
            return () => { };
        }

        // 1. MessageService toast trigger
        var msgMatch = Regex.Match(rawVal, @"(?:MessageService|Message)\.(Success|Info|Warning|Error|Loading)\s*\(\s*""([^""]*)""(?:\s*,\s*([0-9\.]+))?", RegexOptions.IgnoreCase);
        if (msgMatch.Success)
        {
            var method = msgMatch.Groups[1].Value.ToLowerInvariant();
            var content = msgMatch.Groups[2].Value;
            double? duration = msgMatch.Groups[3].Success && double.TryParse(msgMatch.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;

            return () =>
            {
                if (MessageService == null) return;
                switch (method)
                {
                    case "success": MessageService.Success(content, duration ?? 3); break;
                    case "info": MessageService.Info(content, duration ?? 3); break;
                    case "warning": MessageService.Warning(content, duration ?? 3); break;
                    case "error": MessageService.Error(content, duration ?? 3); break;
                    case "loading": MessageService.Loading(content, duration ?? 0); break;
                }
            };
        }

        // 2. NotificationService corner notice trigger
        var notifMatch = Regex.Match(rawVal, @"(?:NotificationService|Notification)\.(Success|Info|Warning|Error)\s*\(\s*""([^""]*)""(?:\s*,\s*""([^""]*)"")?(?:\s*,\s*([0-9\.]+))?", RegexOptions.IgnoreCase);
        if (notifMatch.Success)
        {
            var method = notifMatch.Groups[1].Value.ToLowerInvariant();
            var title = notifMatch.Groups[2].Value;
            var desc = notifMatch.Groups[3].Success ? notifMatch.Groups[3].Value : null;
            double? duration = notifMatch.Groups[4].Success && double.TryParse(notifMatch.Groups[4].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;

            return () =>
            {
                if (NotificationService == null) return;
                switch (method)
                {
                    case "success": NotificationService.Success(title, desc, duration ?? 4.5); break;
                    case "info": NotificationService.Info(title, desc, duration ?? 4.5); break;
                    case "warning": NotificationService.Warning(title, desc, duration ?? 4.5); break;
                    case "error": NotificationService.Error(title, desc, duration ?? 4.5); break;
                }
            };
        }

        // 3. Open Drawer / Modal action
        if (rawVal.Contains("true", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("open", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("modal", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("drawer", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("show", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("edit", StringComparison.OrdinalIgnoreCase))
        {
            return () =>
            {
                _overlayOpen = true;
                StateHasChanged();
            };
        }

        // 4. Close Drawer / Modal action
        if (rawVal.Contains("false", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("close", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("hide", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("cancel", StringComparison.OrdinalIgnoreCase) ||
            rawVal.Contains("save", StringComparison.OrdinalIgnoreCase))
        {
            return () =>
            {
                _overlayOpen = false;
                StateHasChanged();
            };
        }

        return () => { };
    }
}
