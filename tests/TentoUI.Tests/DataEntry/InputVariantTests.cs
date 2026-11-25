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
}
