using TentoUI;

namespace TentoUI.Docs.Components;

/// <summary>
/// AST node representing a parsed markup element or text run.
/// </summary>
public class MarkupNode
{
    public string TagName { get; set; } = string.Empty;
    public string TextContent { get; set; } = string.Empty;
    public Dictionary<string, string> Attributes { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public System.Collections.Generic.List<MarkupNode> Children { get; set; } = new();
}

/// <summary>
/// Stateless, stack-based AST parser and attribute normalizer for TentoUI interactive markup.
/// </summary>
public static class MarkupParser
{
    /// <summary>
    /// Parses markup into a hierarchical AST using a stack-based algorithm.
    /// Handles arbitrarily nested tags of identical names (divs, carousels, cards, panels),
    /// lambda expressions in attributes (@(() => ...)), and nested quotes.
    /// </summary>
    public static System.Collections.Generic.List<MarkupNode> ParseNodes(string input)
    {
        var roots = new System.Collections.Generic.List<MarkupNode>();
        if (string.IsNullOrWhiteSpace(input)) return roots;

        var stack = new Stack<MarkupNode>();
        var pos = 0;
        var len = input.Length;

        while (pos < len)
        {
            var nextLt = input.IndexOf('<', pos);
            var nextRazor = input.IndexOf("@*", pos, StringComparison.Ordinal);

            var nextMarker = -1;
            var isRazorComment = false;
            if (nextLt != -1 && nextRazor != -1)
            {
                if (nextRazor < nextLt)
                {
                    nextMarker = nextRazor;
                    isRazorComment = true;
                }
                else
                {
                    nextMarker = nextLt;
                }
            }
            else if (nextLt != -1)
            {
                nextMarker = nextLt;
            }
            else if (nextRazor != -1)
            {
                nextMarker = nextRazor;
                isRazorComment = true;
            }

            if (nextMarker == -1)
            {
                var text = input[pos..].Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    var textNode = new MarkupNode { TextContent = text };
                    AddNode(textNode, stack, roots);
                }
                break;
            }

            if (nextMarker > pos)
            {
                var text = input[pos..nextMarker].Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    var textNode = new MarkupNode { TextContent = text };
                    AddNode(textNode, stack, roots);
                }
            }

            pos = nextMarker;

            // Razor comments: @* ... *@
            if (isRazorComment)
            {
                var commentEnd = input.IndexOf("*@", pos + 2, StringComparison.Ordinal);
                pos = (commentEnd == -1) ? len : commentEnd + 2;
                continue;
            }

            // HTML comments: <!-- ... -->
            if (pos + 3 < len && input.Substring(pos, 4) == "<!--")
            {
                var commentEnd = input.IndexOf("-->", pos + 4, StringComparison.Ordinal);
                pos = (commentEnd == -1) ? len : commentEnd + 3;
                continue;
            }

            // Find closing tag bracket '>' respecting quotes, parentheses, and lambdas
            var nextGt = FindTagClosingBracket(input, pos + 1);
            if (nextGt == -1) break;

            var rawTagContent = input.Substring(pos + 1, nextGt - pos - 1).Trim();
            pos = nextGt + 1;

            if (string.IsNullOrEmpty(rawTagContent)) continue;

            // Closing tag: </TagName>
            if (rawTagContent.StartsWith('/'))
            {
                var closingTagName = rawTagContent[1..].Trim();
                if (closingTagName.StartsWith("TentoUI.", StringComparison.OrdinalIgnoreCase))
                    closingTagName = closingTagName[8..];

                // Pop matching tag from stack
                if (stack.Count > 0)
                {
                    var found = false;
                    foreach (var item in stack)
                    {
                        if (string.Equals(item.TagName, closingTagName, StringComparison.OrdinalIgnoreCase))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        while (stack.Count > 0)
                        {
                            var top = stack.Pop();
                            if (string.Equals(top.TagName, closingTagName, StringComparison.OrdinalIgnoreCase))
                                break;
                        }
                    }
                }
                continue;
            }

            // Opening tag or self-closing tag
            var isSelfClosing = rawTagContent.EndsWith('/');
            if (isSelfClosing)
                rawTagContent = rawTagContent[..^1].Trim();

            var (tagName, attributes) = ParseTagHeader(rawTagContent);
            if (string.IsNullOrEmpty(tagName)) continue;

            var node = new MarkupNode
            {
                TagName = tagName,
                Attributes = attributes
            };

            AddNode(node, stack, roots);

            if (!isSelfClosing && !IsVoidElement(tagName))
            {
                stack.Push(node);
            }
        }

        return roots;
    }

    public static int FindTagClosingBracket(string input, int startPos)
    {
        var len = input.Length;
        var inQuote = '\0';
        var parenDepth = 0;

        for (var i = startPos; i < len; i++)
        {
            var c = input[i];

            if (inQuote != '\0')
            {
                if (c == '(') parenDepth++;
                else if (c == ')') { if (parenDepth > 0) parenDepth--; }
                else if (c == inQuote && parenDepth == 0)
                {
                    inQuote = '\0';
                }
            }
            else
            {
                if (c == '"' || c == '\'')
                {
                    inQuote = c;
                }
                else if (c == '>')
                {
                    return i;
                }
            }
        }
        return -1;
    }

    private static void AddNode(MarkupNode node, Stack<MarkupNode> stack, System.Collections.Generic.List<MarkupNode> roots)
    {
        if (stack.Count > 0)
            stack.Peek().Children.Add(node);
        else
            roots.Add(node);
    }

    public static (string TagName, Dictionary<string, string> Attributes) ParseTagHeader(string header)
    {
        var attrs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(header)) return (string.Empty, attrs);

        var i = 0;
        var len = header.Length;

        // 1. Tag name
        while (i < len && char.IsWhiteSpace(header[i])) i++;
        var tagStart = i;
        while (i < len && !char.IsWhiteSpace(header[i]) && header[i] != '/' && header[i] != '>') i++;
        if (tagStart == i) return (string.Empty, attrs);

        var tagName = header[tagStart..i];
        if (tagName.StartsWith("TentoUI.", StringComparison.OrdinalIgnoreCase))
            tagName = tagName[8..];

        // 2. Attributes
        while (i < len)
        {
            // Skip whitespace
            while (i < len && char.IsWhiteSpace(header[i])) i++;
            if (i >= len) break;

            if (header[i] == '/' || header[i] == '>')
            {
                i++;
                continue;
            }

            // Attribute name
            var keyStart = i;
            while (i < len && !char.IsWhiteSpace(header[i]) && header[i] != '=' && header[i] != '/' && header[i] != '>')
                i++;
            var rawKey = header[keyStart..i].Trim();
            if (string.IsNullOrEmpty(rawKey)) break;

            // Skip whitespace after key
            while (i < len && char.IsWhiteSpace(header[i])) i++;

            string rawVal;
            if (i < len && header[i] == '=')
            {
                i++; // consume '='
                while (i < len && char.IsWhiteSpace(header[i])) i++;

                if (i < len && (header[i] == '"' || header[i] == '\''))
                {
                    var quoteChar = header[i];
                    i++; // consume opening quote
                    var valStart = i;
                    var parenDepth = 0;

                    while (i < len)
                    {
                        var c = header[i];
                        if (c == '(') parenDepth++;
                        else if (c == ')') { if (parenDepth > 0) parenDepth--; }
                        else if (c == quoteChar && parenDepth == 0)
                        {
                            break;
                        }
                        i++;
                    }

                    rawVal = header[valStart..i];
                    if (i < len && header[i] == quoteChar) i++; // consume closing quote
                }
                else
                {
                    // Bare unquoted value (e.g. key=val)
                    var valStart = i;
                    while (i < len && !char.IsWhiteSpace(header[i]) && header[i] != '/' && header[i] != '>')
                        i++;
                    rawVal = header[valStart..i];
                }
            }
            else
            {
                // Bare flag attribute (e.g. Disabled, Danger, Striped)
                rawVal = "true";
            }

            // Normalize key: strip @bind- or leading @
            var key = rawKey;
            if (key.StartsWith("@bind-", StringComparison.OrdinalIgnoreCase))
                key = key[6..];
            else if (key.StartsWith("@bind:", StringComparison.OrdinalIgnoreCase))
                key = key[6..];
            else if (key.StartsWith("@", StringComparison.OrdinalIgnoreCase))
                key = key[1..];

            // Normalize value: strip leading wrapping quotes
            var val = NormalizeAttributeValue(rawVal);
            attrs[key] = val;
        }

        return (tagName, attrs);
    }

    public static string NormalizeAttributeValue(string val)
    {
        if (string.IsNullOrWhiteSpace(val)) return string.Empty;
        val = val.Trim();

        // Handle @("...") or @"..."
        if (val.StartsWith("@(\"") && val.EndsWith("\")"))
            return val[3..^2];
        if (val.StartsWith("@\"") && val.EndsWith("\""))
            return val[2..^1];

        // Handle IconNames.X -> resolve to canonical icon name
        if (val.StartsWith("@IconNames.", StringComparison.OrdinalIgnoreCase))
            val = LucideIcons.ResolveIconName(val[11..]);
        else if (val.StartsWith("IconNames.", StringComparison.OrdinalIgnoreCase))
            val = LucideIcons.ResolveIconName(val[10..]);

        return val;
    }

    public static string NormalizeEnumString(string val)
    {
        if (string.IsNullOrWhiteSpace(val)) return string.Empty;
        val = val.Trim();
        if (val.StartsWith('@')) val = val[1..].Trim();
        if (val.Contains('.')) val = val[(val.LastIndexOf('.') + 1)..];
        return val;
    }

    public static bool IsVoidElement(string tag) =>
        !string.IsNullOrEmpty(tag) &&
        !char.IsUpper(tag[0]) &&
        (tag.Equals("br", StringComparison.OrdinalIgnoreCase) ||
         tag.Equals("hr", StringComparison.OrdinalIgnoreCase) ||
         tag.Equals("img", StringComparison.OrdinalIgnoreCase) ||
         tag.Equals("input", StringComparison.OrdinalIgnoreCase));

    public static bool IsInlineTag(string tag) =>
        tag.Equals("Button", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("FloatButton", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("BackTop", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Tag", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Badge", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Avatar", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Switch", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Rate", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("ColorPicker", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Icon", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Text", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Link", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("CopyButton", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Sparkline", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Kbd", StringComparison.OrdinalIgnoreCase) ||
        tag.Equals("Gauge", StringComparison.OrdinalIgnoreCase);
}
