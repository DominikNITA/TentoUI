namespace TentoUI.Tests.Layout;

public class SpaceCompactTests : BunitContext
{
    [Fact]
    public void SpaceCompact_Default_RendersHorizontalCompactClasses()
    {
        var cut = Render<SpaceCompact>(p => p
            .AddChildContent("<button>One</button><button>Two</button>"));

        var root = cut.Find("div.tento-space-compact");
        root.ClassList.Should().Contain("tento-space-compact");
        root.ClassList.Should().Contain("tento-space-compact-horizontal");
        root.ClassList.Should().Contain("inline-flex");
        root.ClassList.Should().NotContain("tento-space-compact-block");
    }

    [Fact]
    public void SpaceCompact_VerticalDirection_RendersVerticalClass()
    {
        var cut = Render<SpaceCompact>(p => p
            .Add(x => x.Direction, SpaceDirection.Vertical)
            .AddChildContent("<button>Top</button><button>Bottom</button>"));

        var root = cut.Find("div.tento-space-compact");
        root.ClassList.Should().Contain("tento-space-compact-vertical");
        root.ClassList.Should().Contain("flex-col");
        root.ClassList.Should().NotContain("tento-space-compact-horizontal");
    }

    [Fact]
    public void SpaceCompact_Block_RendersFullWidthFlexClass()
    {
        var cut = Render<SpaceCompact>(p => p
            .Add(x => x.Block, true)
            .AddChildContent("<button>Full</button>"));

        var root = cut.Find("div.tento-space-compact");
        root.ClassList.Should().Contain("tento-space-compact-block");
        root.ClassList.Should().Contain("w-full");
        root.ClassList.Should().Contain("flex");
        root.ClassList.Should().NotContain("inline-flex");
    }

    [Fact]
    public void SpaceCompact_Size_CascadesToChildButtonAndInput_RespectingExplicitOverride()
    {
        var cut = Render<SpaceCompact>(p => p
            .Add(x => x.Size, ComponentSize.Small)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<Input>(0);
                builder.AddAttribute(1, "Value", "hello");
                builder.CloseComponent();

                builder.OpenComponent<Button>(2);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(b => b.AddContent(4, "Inherited")));
                builder.CloseComponent();

                builder.OpenComponent<Button>(5);
                builder.AddAttribute(6, "Size", ComponentSize.Large);
                builder.AddAttribute(7, "ChildContent", (RenderFragment)(b => b.AddContent(8, "Explicit")));
                builder.CloseComponent();
            }));

        var input = cut.Find("input");
        input.ClassList.Should().Contain("text-xs");

        var buttons = cut.FindAll("button");
        buttons.Should().HaveCount(2);
        buttons[0].ClassList.Should().Contain("text-xs");
        buttons[1].ClassList.Should().Contain("text-base");
    }
}
