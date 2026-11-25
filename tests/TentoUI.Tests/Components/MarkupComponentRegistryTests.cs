using FluentAssertions;
using TentoUI.Docs.Components;
using Xunit;

namespace TentoUI.Tests.Components;

public class MarkupComponentRegistryTests
{
    [Theory]
    [InlineData("Button", typeof(Button))]
    [InlineData("button", typeof(Button))]
    [InlineData("Card", typeof(Card))]
    [InlineData("InputNumber", typeof(InputNumber<double>))]
    [InlineData("NumberInput", typeof(NumberInput<double>))]
    [InlineData("Segmented", typeof(Segmented<string>))]
    [InlineData("SegmentedItem", typeof(SegmentedItem<string>))]
    [InlineData("Radio", typeof(Radio<string>))]
    [InlineData("RadioGroup", typeof(RadioGroup<string>))]
    [InlineData("CheckboxGroup", typeof(CheckboxGroup<string>))]
    [InlineData("Select", typeof(Select<string, string>))]
    [InlineData("List", typeof(ListView<string>))]
    [InlineData("ListView", typeof(ListView<string>))]
    [InlineData("Table", typeof(Table<object>))]
    [InlineData("TableColumn", typeof(TableColumn<object>))]
    [InlineData("DataGridVirtual", typeof(DataGridVirtual<object>))]
    [InlineData("KanbanBoard", typeof(KanbanBoard<KanbanCardItem>))]
    [InlineData("StepperForm", typeof(StepperForm<object>))]
    [InlineData("SpaceCompact", typeof(SpaceCompact))]
    [InlineData("Space.Compact", typeof(SpaceCompact))]
    [InlineData("StatisticCountdown", typeof(StatisticCountdown))]
    [InlineData("Statistic.Countdown", typeof(StatisticCountdown))]
    [InlineData("CardMeta", typeof(CardMeta))]
    [InlineData("Card.Meta", typeof(CardMeta))]
    [InlineData("BadgeRibbon", typeof(BadgeRibbon))]
    [InlineData("Badge.Ribbon", typeof(BadgeRibbon))]
    [InlineData("CheckableTag", typeof(CheckableTag))]
    [InlineData("Tag.CheckableTag", typeof(CheckableTag))]
    [InlineData("PageHeader", typeof(PageHeader))]
    [InlineData("Masonry", typeof(Masonry))]
    [InlineData("TentoLocale", typeof(TentoLocale))]
    public void TryResolveComponent_ResolvesNonGenericAndClosedGenericDefaults(string tagName, Type expectedType)
    {
        var resolved = MarkupComponentRegistry.TryResolveComponent(tagName, out var componentType);

        resolved.Should().BeTrue();
        componentType.Should().Be(expectedType);
    }

    [Fact]
    public void TryResolveComponent_ReturnsFalse_ForUnknownTag()
    {
        var resolved = MarkupComponentRegistry.TryResolveComponent("NonExistentWidget", out var componentType);

        resolved.Should().BeFalse();
        componentType.Should().BeNull();
    }

    [Fact]
    public void GetParameterProperties_ReturnsCachedParameterPropertiesCaseInsensitively()
    {
        var props = MarkupComponentRegistry.GetParameterProperties(typeof(Button));

        props.Should().ContainKey("Type");
        props.Should().ContainKey("type");
        props.Should().ContainKey("Danger");
        props["Type"].PropertyType.Should().Be(typeof(ButtonType));
    }

    [Fact]
    public void TryCoerceAttributeValue_CoercesPrimitiveNullableDateAndEnumTypes()
    {
        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(string), "hello", out var strVal).Should().BeTrue();
        strVal.Should().Be("hello");

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(bool), "@true", out var boolTrue).Should().BeTrue();
        boolTrue.Should().Be(true);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(bool), "1", out var boolOne).Should().BeTrue();
        boolOne.Should().Be(true);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(bool), "", out var boolEmpty).Should().BeTrue();
        boolEmpty.Should().Be(true);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(bool), "false", out var boolFalse).Should().BeTrue();
        boolFalse.Should().Be(false);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(int), "42", out var intVal).Should().BeTrue();
        intVal.Should().Be(42);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(int), "not-an-int", out var intFallback).Should().BeTrue();
        intFallback.Should().Be(0);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(double), "3.5", out var dblVal).Should().BeTrue();
        dblVal.Should().Be(3.5d);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(decimal), "12.75", out var decVal).Should().BeTrue();
        decVal.Should().Be(12.75m);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(DateTime), "Today", out var dtToday).Should().BeTrue();
        dtToday.Should().Be(DateTime.Today);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(DateTime?), "2026-05-01", out var dtParsed).Should().BeTrue();
        dtParsed.Should().Be(new DateTime(2026, 5, 1));

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(DateOnly), "Today", out var doToday).Should().BeTrue();
        doToday.Should().Be(DateOnly.FromDateTime(DateTime.Today));

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(DateOnly), "2026-05-01", out var doParsed).Should().BeTrue();
        doParsed.Should().Be(new DateOnly(2026, 5, 1));

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(TimeOnly), "14:30", out var toParsed).Should().BeTrue();
        toParsed.Should().Be(new TimeOnly(14, 30));

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(ButtonType), "ButtonType.Primary", out var enumVal).Should().BeTrue();
        enumVal.Should().Be(ButtonType.Primary);

        MarkupComponentRegistry.TryCoerceAttributeValue(typeof(object), "raw-obj", out var objVal).Should().BeTrue();
        objVal.Should().Be("raw-obj");
    }
}
