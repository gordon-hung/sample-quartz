using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SampleQuartz.ServiceDefaults;

/// <summary>
/// Web API plumbing shared by the sample apps. The Quartz setup itself stays in the Program.cs of each app.
/// </summary>
public static class ServiceDefaultsExtensions
{
	/// <summary>
	/// Adds controllers, OpenAPI and the system clock.
	/// </summary>
	public static WebApplicationBuilder AddServiceDefaults(this WebApplicationBuilder builder)
	{
		builder.Services.AddControllers();

		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		builder.Services.AddOpenApi();

		builder.Services.AddSingleton(TimeProvider.System);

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
		}

		app.UseHttpsRedirection();

		app.UseAuthorization();

		app.MapControllers();

		return app;
	}
}
