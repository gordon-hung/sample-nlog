using NLog.Extensions.Logging;
using SampleNLog.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and health checks shared by every sample app
builder.AddServiceDefaults();

// Learn more about configuring NLog at https://github.com/nlog/nlog/wiki
// The targets come from nlog.config
builder.Services.AddLogging(logger =>
{
	logger.ClearProviders();
	logger.SetMinimumLevel(LogLevel.Trace);
	logger.AddNLog();
});

var app = builder.Build();

app.UseServiceDefaults();

await app.RunAsync().ConfigureAwait(false);
