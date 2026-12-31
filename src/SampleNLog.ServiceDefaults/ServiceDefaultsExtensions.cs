using System.Net.Mime;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace SampleNLog.ServiceDefaults;

/// <summary>
/// Web API plumbing shared by every sample app. The NLog setup itself stays in the Program.cs and nlog.config of each app.
/// </summary>
public static class ServiceDefaultsExtensions
{
	/// <summary>
	/// Adds controllers, OpenAPI and health checks.
	/// </summary>
	public static WebApplicationBuilder AddServiceDefaults(this WebApplicationBuilder builder)
	{
		builder.Services
			.AddRouting(options => options.LowercaseUrls = true)
			.AddControllers(options =>
			{
				options.Filters.Add(new ProducesAttribute(MediaTypeNames.Application.Json));
				options.Filters.Add(new ConsumesAttribute(MediaTypeNames.Application.Json));
			})
			.AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		builder.Services.AddOpenApi();

		// Learn more about configuring HealthChecks at https://learn.microsoft.com/zh-tw/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-9.0
		builder.Services.AddHealthChecks()
			.AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);

		return builder;
	}

	/// <summary>
	/// Configures the HTTP request pipeline.
	/// </summary>
	public static WebApplication UseServiceDefaults(this WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();
			app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1"));// swagger/
			app.UseReDoc(options => options.SpecUrl("/openapi/v1.json"));//api-docs/
			app.MapScalarApiReference();//scalar/v1
		}

		app.UseHttpsRedirection();

		app.UseAuthorization();

		app.MapControllers();

		app.UseHealthChecks("/live", CreateHealthCheckOptions(check => check.Tags.Contains("live")));
		app.UseHealthChecks("/healthz", CreateHealthCheckOptions(_ => true));

		return app;
	}

	private static HealthCheckOptions CreateHealthCheckOptions(Func<HealthCheckRegistration, bool> predicate)
		=> new()
		{
			Predicate = predicate,
			ResultStatusCodes =
			{
				[HealthStatus.Healthy] = StatusCodes.Status200OK,
				[HealthStatus.Degraded] = StatusCodes.Status200OK,
				[HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
			}
		};
}
