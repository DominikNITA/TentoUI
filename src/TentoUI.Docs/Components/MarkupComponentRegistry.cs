using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using TentoUI;

namespace TentoUI.Docs.Components;

/// <summary>
/// Reflection-backed registry of TentoUI components, closed-generic defaults,
/// cached [Parameter] properties, and pure string-to-CLR attribute coercion.
/// </summary>
public static class MarkupComponentRegistry
{
    private static readonly Dictionary<string, Type> s_componentMap = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> s_parameterCache = new();

    static MarkupComponentRegistry()
    {
        // 1. Scan and register all non-generic component types from TentoUI assembly
        var tentoTypes = typeof(Button).Assembly.GetTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && !t.IsAbstract);

        foreach (var type in tentoTypes)
        {
            if (!type.IsGenericTypeDefinition)
            {
                s_componentMap[type.Name] = type;
            }
        }

        // 2. Register closed generic components with standard/sensible default type arguments
        s_componentMap["DatePicker"] = typeof(DatePicker<DateTime?>);
        s_componentMap["DateRangePicker"] = typeof(DateRangePicker<DateTime?>);
        s_componentMap["InputNumber"] = typeof(InputNumber<double>);
        s_componentMap["NumberInput"] = typeof(NumberInput<double>);
        s_componentMap["Segmented"] = typeof(Segmented<string>);
        s_componentMap["SegmentedItem"] = typeof(SegmentedItem<string>);
        s_componentMap["Radio"] = typeof(Radio<string>);
        s_componentMap["RadioGroup"] = typeof(RadioGroup<string>);
        s_componentMap["CheckboxGroup"] = typeof(CheckboxGroup<string>);
        s_componentMap["Select"] = typeof(Select<string, string>);
        s_componentMap["List"] = typeof(ListView<string>);
        s_componentMap["ListView"] = typeof(ListView<string>);
        s_componentMap["Table"] = typeof(Table<object>);
        s_componentMap["TableColumn"] = typeof(TableColumn<object>);
        s_componentMap["DataGridVirtual"] = typeof(DataGridVirtual<object>);
        s_componentMap["KanbanBoard"] = typeof(KanbanBoard<KanbanCardItem>);
        s_componentMap["StepperForm"] = typeof(StepperForm<object>);

        // 2b. Register dotted Ant Design-style sub-component aliases
        s_componentMap["Space.Compact"] = typeof(SpaceCompact);
        s_componentMap["Statistic.Countdown"] = typeof(StatisticCountdown);
        s_componentMap["Card.Meta"] = typeof(CardMeta);
        s_componentMap["Badge.Ribbon"] = typeof(BadgeRibbon);
        s_componentMap["Tag.CheckableTag"] = typeof(CheckableTag);

        // 3. Precache parameter properties for fast runtime resolution
        foreach (var (_, type) in s_componentMap)
        {
            CacheParametersForType(type);
        }
    }

    public static bool TryResolveComponent(string tagName, out Type? componentType) =>
        s_componentMap.TryGetValue(tagName, out componentType);

    public static IReadOnlyDictionary<string, PropertyInfo> GetParameterProperties(Type type)
    {
        if (!s_parameterCache.TryGetValue(type, out var dict))
        {
            dict = CacheParametersForType(type);
        }
        return dict;
    }

    public static bool TryCoerceAttributeValue(Type propertyType, string rawVal, out object? value)
    {
        var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (targetType == typeof(string))
        {
            value = rawVal;
            return true;
        }

        if (targetType == typeof(bool))
        {
            value = string.Equals(rawVal, "true", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(rawVal, "@true", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(rawVal, "1", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrEmpty(rawVal);
            return true;
        }

        if (targetType == typeof(int))
        {
            value = int.TryParse(rawVal, NumberStyles.Any, CultureInfo.InvariantCulture, out var iVal)
                ? iVal
                : 0;
            return true;
        }

        if (targetType == typeof(double))
        {
            if (double.TryParse(rawVal, NumberStyles.Any, CultureInfo.InvariantCulture, out var dVal))
            {
                value = dVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(float))
        {
            if (float.TryParse(rawVal, NumberStyles.Any, CultureInfo.InvariantCulture, out var fVal))
            {
                value = fVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(decimal))
        {
            if (decimal.TryParse(rawVal, NumberStyles.Any, CultureInfo.InvariantCulture, out var mVal))
            {
                value = mVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(DateTime))
        {
            var cleanDate = rawVal.Trim().Trim('"', '\'', '@', '(', ')');
            if (string.Equals(cleanDate, "DateTime.Today", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanDate, "Today", StringComparison.OrdinalIgnoreCase))
            {
                value = DateTime.Today;
                return true;
            }
            if (string.Equals(cleanDate, "DateTime.Now", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanDate, "Now", StringComparison.OrdinalIgnoreCase))
            {
                value = DateTime.Now;
                return true;
            }
            if (DateTime.TryParse(cleanDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dtVal) ||
                DateTime.TryParse(cleanDate, out dtVal))
            {
                value = dtVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(DateOnly))
        {
            var cleanDate = rawVal.Trim().Trim('"', '\'', '@', '(', ')');
            if (string.Equals(cleanDate, "DateTime.Today", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanDate, "Today", StringComparison.OrdinalIgnoreCase) ||
                cleanDate.Contains("FromDateTime", StringComparison.OrdinalIgnoreCase))
            {
                value = DateOnly.FromDateTime(DateTime.Today);
                return true;
            }
            if (DateOnly.TryParse(cleanDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var doVal) ||
                DateOnly.TryParse(cleanDate, out doVal))
            {
                value = doVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(TimeOnly))
        {
            var cleanTime = rawVal.Trim().Trim('"', '\'', '@', '(', ')');
            if (string.Equals(cleanTime, "DateTime.Now", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanTime, "Now", StringComparison.OrdinalIgnoreCase) ||
                cleanTime.Contains("FromDateTime", StringComparison.OrdinalIgnoreCase))
            {
                value = TimeOnly.FromDateTime(DateTime.Now);
                return true;
            }
            if (TimeOnly.TryParse(cleanTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var toVal) ||
                TimeOnly.TryParse(cleanTime, out toVal))
            {
                value = toVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType.IsEnum)
        {
            var cleanEnum = MarkupParser.NormalizeEnumString(rawVal);
            if (Enum.TryParse(targetType, cleanEnum, ignoreCase: true, out var enumVal))
            {
                value = enumVal;
                return true;
            }
            value = null;
            return false;
        }

        if (targetType == typeof(object))
        {
            // Support numeric and (int, int) tuple literals (e.g. Masonry Gutter="16" or Gutter="@((24, 12))")
            var trimmed = rawVal.Trim();
            if (int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var intObj))
            {
                value = intObj;
                return true;
            }

            var tupleCandidate = trimmed.TrimStart('@').Trim('(', ')').Trim();
            var parts = tupleCandidate.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 &&
                int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var first) &&
                int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var second))
            {
                value = (first, second);
                return true;
            }

            value = (object)rawVal;
            return true;
        }

        value = null;
        return false;
    }

    private static Dictionary<string, PropertyInfo> CacheParametersForType(Type type)
    {
        var dict = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetCustomAttribute<ParameterAttribute>() != null)
            .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
        s_parameterCache[type] = dict;
        return dict;
    }
}
