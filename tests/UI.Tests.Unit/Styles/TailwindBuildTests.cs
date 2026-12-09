using Bunit;

using FluentAssertions;

using UI.Components.Layout;

namespace UI.Tests.Unit.Styles;

public class TailwindBuildTests : BunitContext
{
	private const string _layoutUtilityClass = "min-h-screen";

	[Fact]
	public void Build_WritesTheCompiledTailwindCssToWwwroot()
	{
		string cssPath = Path.Combine(FindRepoRoot(), "src", "UI", "wwwroot", "tailwind.css");

		File.Exists(cssPath).Should().BeTrue($"dotnet build compiles src/UI/Styles/app.css to {cssPath}");
	}

	[Fact]
	public void CompiledTailwindCss_ContainsAUtilityClassThatMainLayoutUses()
	{
		IRenderedComponent<MainLayout> cut = Render<MainLayout>();
		cut.Find("div.page").ClassList.Should().Contain(_layoutUtilityClass);

		string css = File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "UI", "wwwroot", "tailwind.css"));

		css.Should().Contain($".{_layoutUtilityClass}");
	}

	private static string FindRepoRoot()
	{
		DirectoryInfo? dir = new(AppContext.BaseDirectory);

		while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Auth0Management.slnx")))
		{
			dir = dir.Parent;
		}

		return dir?.FullName ?? throw new InvalidOperationException("Auth0Management.slnx not found above the test output folder.");
	}
}
