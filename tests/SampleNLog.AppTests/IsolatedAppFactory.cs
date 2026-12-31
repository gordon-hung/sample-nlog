using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using NLog;
using NLog.Config;
using NLog.Targets;

// The NLog configuration is shared by the whole process.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace SampleNLog.AppTests;

/// <summary>
/// Hosts the startup pipeline of the app that contains <typeparamref name="TMarker"/> in memory. The only NLog target is
/// <see cref="Logs"/>, so no log reaches Elasticsearch, Loki, Seq or Sentry.
/// </summary>
public sealed class IsolatedAppFactory<TMarker>(string environment = "Development") : WebApplicationFactory<TMarker>
	where TMarker : class
{
	public MemoryTarget Logs { get; } = new("memory") { Layout = "${level}|${logger:shortName=true}|${message}|${exception:format=message}" };

	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("Logging:LogLevel:Default", "Trace");

	protected override IHost CreateHost(IHostBuilder builder)
	{
		// Set before the app starts, so that NLog never loads an nlog.config file.
		var configuration = new LoggingConfiguration();
		configuration.AddRuleForAllLevels(Logs);
		LogManager.Configuration = configuration;

		return base.CreateHost(builder);
	}
}
