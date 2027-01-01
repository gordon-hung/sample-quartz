using SampleQuartz.AppCronSchedule.JobHandlers;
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

	//建立 job
	var jobKey = new JobKey(nameof(PerSecondCronJobHandler));
	q.AddJob<PerSecondCronJobHandler>(jobKey);
	//建立 trigger(規則) 來觸發 job
	q.AddTrigger(t => t
		.WithIdentity(nameof(PerSecondCronJobHandler))
		.ForJob(jobKey)
		.StartNow()
		.WithCronSchedule("0 */1 * * * ?", x => x.InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai")))
	);
});

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

var app = builder.Build();

app.UseServiceDefaults();

await app.RunAsync().ConfigureAwait(false);
