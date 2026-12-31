using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NLog;

namespace SampleNLog.AppTests;

/// <summary>
/// The five apps only differ in their NLog targets, so they share the same tests.
/// </summary>
public abstract class AppTests<TMarker> where TMarker : class
{
	[Theory]
	[InlineData("/Error", "Error|LoggersController|This is an error message|")]
	[InlineData("/Info", "Info|LoggersController|This is an info message|")]
	[InlineData("/Warning", "Warn|LoggersController|This is a warning message|")]
	[InlineData("/Debug", "Debug|LoggersController|This is a debug message|")]
	[InlineData("",
		"Trace|LoggersController|This is a trace message|",
		"Warn|LoggersController|This is a warning message|",
		"Error|LoggersController|An error occurred while logging|An error occurred while logging",
		"Info|LoggersController|Logging completed|")]
	public async Task Loggers_Endpoint_Writes_To_NLog(string path, params string[] expected)
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync($"/api/Loggers{path}");

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		// The logger name must be the controller of the app, not the shared base class.
		var prefix = $"{typeof(TMarker).Namespace}.";
		Assert.Equal(expected, factory.Logs.Logs.Where(x => x.Contains($"|{prefix}LoggersController|")).Select(x => x.Replace(prefix, string.Empty)));
	}

	[Fact]
	public async Task Info_Describes_The_App()
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();

		var info = await client.GetFromJsonAsync<JsonElement>("/api/info");

		Assert.Equal(typeof(TMarker).Assembly.GetName().Name, info.GetProperty("application").GetString());
		Assert.Equal("Development", info.GetProperty("environment").GetString());
	}

	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory<TMarker>(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}

	[Fact]
	public void The_Memory_Target_Is_The_Only_Target()
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var client = factory.CreateClient();

		Assert.Same(factory.Logs, Assert.Single(LogManager.Configuration!.AllTargets));
	}
}

public sealed class AppConsoleTests : AppTests<AppConsole.Controllers.InfoController>;

public sealed class AppElasticsearchTests : AppTests<AppElasticsearch.Controllers.InfoController>;

public sealed class AppLokiTests : AppTests<AppLoki.Controllers.InfoController>;

public sealed class AppSentryTests : AppTests<AppSentry.Controllers.InfoController>;

public sealed class AppSeqTests : AppTests<AppSeq.Controllers.InfoController>;
