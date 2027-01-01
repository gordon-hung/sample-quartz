using SampleQuartz.AppSimpleSchedule.JobHandlers;
using SampleQuartz.ServiceDefaults;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI and the system clock shared by the sample apps
builder.AddServiceDefaults();

// Learn more about configuring OpenAPI at https://www.quartz-scheduler.net/documentation/quartz-3.x/quick-start.html
builder.Services.AddQuartz(q =>
{
	q.UseSimpleTypeLoader();
	q.UseInMemoryStore();
	q.ScheduleJob<PerSecondSimpleJobHandler>(trigger => trigger
		.WithIdentity(nameof(PerSecondSimpleJobHandler))
		.StartNow()
		.WithSimpleSchedule(x => x.WithIntervalInSeconds(1).RepeatForever())
	);
});

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

var app = builder.Build();

app.UseServiceDefaults();

await app.RunAsync().ConfigureAwait(false);
