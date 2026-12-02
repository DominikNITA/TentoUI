using DatePicker = TentoUI.DatePicker<System.DateTime?>;

namespace TentoUI.Tests.DataEntry;

public class InputVariantTests : BunitContext
{
    [Theory]
    [InlineData(InputVariant.Outlined, "tento-variant-outlined", "outlined")]
    [InlineData(InputVariant.Filled, "tento-variant-filled", "filled")]
    [InlineData(InputVariant.Borderless, "tento-variant-borderless", "borderless")]
    [InlineData(InputVariant.Underlined, "tento-variant-underlined", "underlined")]
    public void Input_RendersVariantClassesAndDataAttribute(InputVariant variant, string expectedClass, string expectedDataVariant)
    {
        var cut = Render<Input>(p => p.Add(x => x.Variant, variant));

        var wrapper = cut.Find(".tento-input-wrapper");
        wrapper.ClassList.Should().Contain(expectedClass);
        wrapper.GetAttribute("data-variant").Should().Be(expectedDataVariant);
    }

    [Fact]
    public void Input_InheritsInputVariantFromTentoConfigProvider_AndAllowsPerComponentOverride()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.InputVariant, InputVariant.Filled)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Input>(0);
                builder.AddAttribute(1, "Class", "inherited-input");
                builder.CloseComponent();

                builder.OpenComponent<Input>(2);
                builder.AddAttribute(3, "Class", "overridden-input");
                builder.AddAttribute(4, "Variant", InputVariant.Underlined);
                builder.CloseComponent();
            }));

        var inherited = cut.Find(".inherited-input");
        inherited.ClassList.Should().Contain("tento-variant-filled");
        inherited.GetAttribute("data-variant").Should().Be("filled");

        var overridden = cut.Find(".overridden-input");
        overridden.ClassList.Should().Contain("tento-variant-underlined");
        overridden.GetAttribute("data-variant").Should().Be("underlined");
    }

    [Fact]
    public void NestedTentoConfigProvider_InheritsParentInputVariant_WhenOmitted()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.InputVariant, InputVariant.Borderless)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<TentoConfigProvider>(0);
                builder.AddAttribute(1, "ChildContent", (RenderFragment)(inner =>
                {
                    inner.OpenComponent<Input>(0);
                    inner.CloseComponent();
                }));
                builder.CloseComponent();
            }));

        var wrapper = cut.Find(".tento-input-wrapper");
        wrapper.ClassList.Should().Contain("tento-variant-borderless");
        wrapper.GetAttribute("data-variant").Should().Be("borderless");
    }

    [Fact]
    public void Input_UnderlinedErrorAndWarning_HighlightsBottomBorderWithoutBoxRing()
    {
        var errorCut = Render<Input>(p => p
            .Add(x => x.Variant, InputVariant.Underlined)
            .Add(x => x.Status, ComponentStatus.Error));
        var errorWrapper = errorCut.Find(".tento-input-wrapper");
        errorWrapper.ClassList.Should().Contain("border-0");
        errorWrapper.ClassList.Should().Contain("border-b");
        errorWrapper.ClassList.Should().Contain("border-b-red-500");
        errorWrapper.ClassList.Should().Contain("focus-within:ring-0");

        var warnCut = Render<Input>(p => p
            .Add(x => x.Variant, InputVariant.Underlined)
            .Add(x => x.Status, ComponentStatus.Warning));
        var warnWrapper = warnCut.Find(".tento-input-wrapper");
        warnWrapper.ClassList.Should().Contain("border-b-amber-500");
        warnWrapper.ClassList.Should().Contain("focus-within:ring-0");
    }

    [Fact]
    public void Input_BorderlessErrorAndWarning_StaysBorderlessWithTintedBackgroundAndText()
    {
        var errorCut = Render<Input>(p => p
            .Add(x => x.Variant, InputVariant.Borderless)
            .Add(x => x.Status, ComponentStatus.Error));
        var errorWrapper = errorCut.Find(".tento-input-wrapper");
        errorWrapper.ClassList.Should().Contain("border-0");
        errorWrapper.ClassList.Should().Contain("text-red-600");
        errorWrapper.ClassList.Should().Contain("bg-red-50/60");

        var warnCut = Render<Input>(p => p
            .Add(x => x.Variant, InputVariant.Borderless)
            .Add(x => x.Status, ComponentStatus.Warning));
        var warnWrapper = warnCut.Find(".tento-input-wrapper");
        warnWrapper.ClassList.Should().Contain("border-0");
        warnWrapper.ClassList.Should().Contain("text-amber-600");
        warnWrapper.ClassList.Should().Contain("bg-amber-50/60");
    }

    [Theory]
    [InlineData(InputVariant.Outlined, "tento-variant-outlined", "outlined")]
    [InlineData(InputVariant.Filled, "tento-variant-filled", "filled")]
    [InlineData(InputVariant.Borderless, "tento-variant-borderless", "borderless")]
    [InlineData(InputVariant.Underlined, "tento-variant-underlined", "underlined")]
    public void AllRemainingEightFormControls_RenderAllFourVariants(InputVariant variant, string expectedClass, string expectedDataVariant)
    {
        var textAreaCut = Render<TextArea>(p => p.Add(x => x.Variant, variant));
        var textAreaEl = textAreaCut.Find("textarea");
        textAreaEl.ClassList.Should().Contain(expectedClass);
        textAreaEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var inputNumberCut = Render<InputNumber<int>>(p => p.Add(x => x.Variant, variant));
        var inputNumberEl = inputNumberCut.Find(".tento-input-number");
        inputNumberEl.ClassList.Should().Contain(expectedClass);
        inputNumberEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var selectCut = Render<Select<string, string>>(p => p.Add(x => x.Variant, variant));
        var selectEl = selectCut.Find(".tento-select-selector");
        selectEl.ClassList.Should().Contain(expectedClass);
        selectEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var autoCompleteCut = Render<AutoComplete>(p => p.Add(x => x.Variant, variant));
        var autoCompleteEl = autoCompleteCut.Find(".tento-autocomplete input");
        autoCompleteEl.ClassList.Should().Contain(expectedClass);
        autoCompleteEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var datePickerCut = Render<DatePicker>(p => p.Add(x => x.Variant, variant));
        var datePickerEl = datePickerCut.Find(".tento-datepicker [data-variant]");
        datePickerEl.ClassList.Should().Contain(expectedClass);
        datePickerEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var timePickerCut = Render<TimePicker>(p => p.Add(x => x.Variant, variant));
        var timePickerEl = timePickerCut.Find(".tento-timepicker input");
        timePickerEl.ClassList.Should().Contain(expectedClass);
        timePickerEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var cascaderCut = Render<Cascader>(p => p.Add(x => x.Variant, variant));
        var cascaderEl = cascaderCut.Find(".tento-cascader input");
        cascaderEl.ClassList.Should().Contain(expectedClass);
        cascaderEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);

        var treeSelectCut = Render<TreeSelect>(p => p.Add(x => x.Variant, variant));
        var treeSelectEl = treeSelectCut.Find(".tento-treeselect input");
        treeSelectEl.ClassList.Should().Contain(expectedClass);
        treeSelectEl.GetAttribute("data-variant").Should().Be(expectedDataVariant);
    }

    [Fact]
    public void AllNineFormControls_InheritFromTentoConfigProvider_AndSupportStatusVariants()
    {
        var cut = Render<TentoConfigProvider>(p => p
            .Add(x => x.InputVariant, InputVariant.Underlined)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Input>(0);
                builder.AddAttribute(1, "Status", ComponentStatus.Error);
                builder.CloseComponent();

                builder.OpenComponent<TextArea>(2);
                builder.AddAttribute(3, "Status", ComponentStatus.Warning);
                builder.CloseComponent();

                builder.OpenComponent<InputNumber<int>>(4);
                builder.CloseComponent();

                builder.OpenComponent<Select<string, string>>(5);
                builder.CloseComponent();

                builder.OpenComponent<AutoComplete>(6);
                builder.CloseComponent();

                builder.OpenComponent<DatePicker>(7);
                builder.CloseComponent();

                builder.OpenComponent<TimePicker>(8);
                builder.CloseComponent();

                builder.OpenComponent<Cascader>(9);
                builder.CloseComponent();

                builder.OpenComponent<TreeSelect>(10);
                builder.CloseComponent();
            }));

        var variantNodes = cut.FindAll("[data-variant='underlined']");
        variantNodes.Count.Should().Be(9);

        cut.Find(".tento-input-wrapper").ClassList.Should().Contain("border-b-red-500");
        cut.Find("textarea").ClassList.Should().Contain("border-b-amber-500");
    }
}
