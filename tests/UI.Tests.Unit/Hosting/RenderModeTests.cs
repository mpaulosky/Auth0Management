using System.Reflection;

using FluentAssertions;

namespace UI.Tests.Unit.Hosting;

public class RenderModeTests
{
	[Fact]
	public void UI_ReferencesServerInteractivity_AndNotWebAssembly()
	{
		Assembly ui = typeof(UI.Components.Routes).Assembly;

		IEnumerable<string?> references = ui.GetReferencedAssemblies().Select(a => a.Name);

		references.Should().Contain("Microsoft.AspNetCore.Components.Server");
		references.Should().NotContain(name => name!.Contains("WebAssembly"));
	}
}
