using Quartz;

namespace SampleQuartz.ServiceDefaults;

/// <summary>
/// Cron job registration for the apps that demonstrate something else. SampleQuartz.AppCronSchedule shows every step.
/// </summary>
public static class CronJobExtensions
{
	/// <summary>
	/// Adds a job and the cron trigger that starts it. Both are named after the job class.
	/// </summary>
	public static IServiceCollectionQuartzConfigurator AddCronJob<TJob>(this IServiceCollectionQuartzConfigurator quartz, string cronExpression)
		where TJob : IJob
	{
		//建立 job
		var jobKey = new JobKey(typeof(TJob).Name);
		quartz.AddJob<TJob>(jobKey);
		//建立 trigger(規則) 來觸發 job
		quartz.AddTrigger(t => t
			.WithIdentity(typeof(TJob).Name)
			.ForJob(jobKey)
			.StartNow()
			.WithCronSchedule(cronExpression, x => x.InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai"))));

		return quartz;
	}
}
