using Bunit;

using FluentAssertions;

using UI.Components.Pages;

namespace UI.Tests.Unit.Components.Pages;

public class ErrorTests : BunitContext
{
	[Fact]
	public void Error_RendersItsHeading_AndHidesAnEmptyRequestId()
	{
		IRenderedComponent<Error> cut = Render<Error>();

		cut.Find("h1").TextContent.Should().Be("Error.");
		cut.FindAll("code").Should().BeEmpty();
	}
}
