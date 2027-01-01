using SampleQuartz.AppSentry.JobHandlers;
using SampleQuartz.ServiceDefaults;
using Quartz;
using Serilog;
using Serilog.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and the system clock shared by the sample apps
builder.AddServiceDefaults();

// Learn more about configuring OpenAPI at https://www.quartz-scheduler.net/documentation/quartz-3.x/quick-start.html
builder.Services.AddQuartz(q =>
{
	q.UseSimpleTypeLoader();
	q.UseInMemoryStore();

	q.AddCronJob<PerMinuteCronJobHandler>("0 */1 * * * ?");
	q.AddCronJob<PerMinuteCronExceptionJobHandler>("0 */1 * * * ?");
});

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

// Learn more about configuring  Serilog at https://github.com/serilog/serilog/wiki/Configuration-Basics
Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(builder.Configuration)
	.Enrich.WithExceptionDetails()
	.Enrich.WithProperty("ApplicationName", builder.Environment.ApplicationName)
	.Enrich.WithProperty("EnvironmentName", builder.Environment.EnvironmentName)
	.Enrich.WithProperty("RuntimeId", SequentialGuid.GuidV7.NewGuid())
	.Enrich.WithProperty("ApplicationStartAt", DateTimeOffset.UtcNow.ToString("u"))
	.Enrich.WithTraceIdentifier()
	.MinimumLevel.Debug()
	.CreateLogger();

builder.Logging.ClearProviders().AddSerilog();

builder.Host.UseSerilog();

// Learn more about configuring  Sentry at https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/
builder.WebHost.UseSentry();

builder.Services.AddQuartzHostedService(options =>
	// 主程式關閉時，會確保當前任務已經完成
	options.WaitForJobsToComplete = true);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseSentryTracing();

app.MapControllers();

await app.RunAsync().ConfigureAwait(false);
