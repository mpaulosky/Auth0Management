using Bunit;

using FluentAssertions;

using UI.Components.Pages;

namespace UI.Tests.Unit.Components.Pages;

public class NotFoundTests : BunitContext
{
	[Fact]
	public void NotFound_RendersItsHeading()
	{
		IRenderedComponent<NotFound> cut = Render<NotFound>();

		cut.Find("h1").TextContent.Should().Be("Not Found");
	}
}
