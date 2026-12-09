IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject(AppHostResources.Ui, "../UI/UI.csproj");

builder.Build().Run();

/// <summary>
/// Entry point of the AppHost; public so tests can start it with
/// <c>DistributedApplicationTestingBuilder.CreateAsync&lt;Program&gt;()</c>.
/// </summary>
public partial class Program;
