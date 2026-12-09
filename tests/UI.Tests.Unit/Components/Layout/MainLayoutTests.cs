using Bunit;

using FluentAssertions;

using UI.Components.Layout;

namespace UI.Tests.Unit.Components.Layout;

public class MainLayoutTests : BunitContext
{
	[Fact]
	public void MainLayout_RendersTheNavMenu()
	{
		IRenderedComponent<MainLayout> cut = Render<MainLayout>();

		cut.FindComponent<NavMenu>().Should().NotBeNull();
		cut.Find("nav").Should().NotBeNull();
	}
}
