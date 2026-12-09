using System.Net;

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

namespace AppHost.Tests.Integration;

public class UiHealthTests
{
	private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(3);

	[Fact]
	public async Task AppHost_StartsUi_AndUiHealthEndpointReturnsOk()
	{
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		IDistributedApplicationTestingBuilder appHost =
			await DistributedApplicationTestingBuilder.CreateAsync<Program>(cancellationToken);

		// The UI redirects to HTTPS. CI runners do not trust the local dev certificate, so the
		// test client accepts it. Test-only, loopback-only.
		appHost.Services.ConfigureHttpClientDefaults(client =>
			client.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
			{
				ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
			}));

		await using DistributedApplication app = await appHost.BuildAsync(cancellationToken)
			.WaitAsync(StartupTimeout, cancellationToken);
		await app.StartAsync(cancellationToken).WaitAsync(StartupTimeout, cancellationToken);

		await app.ResourceNotifications.WaitForResourceAsync(AppHostResources.Ui, KnownResourceStates.Running, cancellationToken)
			.WaitAsync(StartupTimeout, cancellationToken);

		using HttpClient httpClient = app.CreateHttpClient(AppHostResources.Ui, "http");
		using HttpResponseMessage response = await httpClient.GetAsync("/health", cancellationToken);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}
}
