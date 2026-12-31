using Microsoft.Extensions.Logging;
using NSubstitute;
using Quartz;

namespace SampleQuartz.AppTests;

public sealed class JobHandlerTests
{
	private readonly IJobExecutionContext _context = Substitute.For<IJobExecutionContext>();

	[Fact]
	public void AppCronSchedule_Logs_And_Keeps_Working()
		=> AssertStarted<AppCronSchedule.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));

	[Fact]
	public void AppDisallowConcurrentExecution_Logs_And_Keeps_Working()
		=> AssertStarted<AppDisallowConcurrentExecution.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));

	[Fact]
	public void AppDisallowConcurrentExecution_V2_Logs_And_Keeps_Working()
		=> AssertStarted<AppDisallowConcurrentExecution.JobHandlers.PerSecondCronV2JobHandler>(logger => new(logger, TimeProvider.System));

	[Fact]
	public void AppOpenTelemetry_Logs_And_Keeps_Working()
		=> AssertStarted<AppOpenTelemetry.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));

	[Fact]
	public void AppSimpleSchedule_Logs_And_Keeps_Working()
		=> AssertStarted<AppSimpleSchedule.JobHandlers.PerSecondSimpleJobHandler>(logger => new(logger, TimeProvider.System));

	[Fact]
	public async Task AppCrystalQuartz_Counts_Executions()
	{
		var logger = new RecordingLogger<AppCrystalQuartz.JobHandlers.PerSecondCronJobHandler>();
		var sut = new AppCrystalQuartz.JobHandlers.PerSecondCronJobHandler(logger, TimeProvider.System);

		await sut.Execute(_context);
		await sut.Execute(_context);

		Assert.Collection(logger.Messages, x => Assert.EndsWith("Count:0", x), x => Assert.EndsWith("Count:1", x));
	}

	[Fact]
	public async Task AppSentry_Jobs_Finish_Even_When_The_Work_Fails()
	{
		var logger = new RecordingLogger<AppSentry.JobHandlers.PerMinuteCronJobHandler>();
		var failingLogger = new RecordingLogger<AppSentry.JobHandlers.PerMinuteCronExceptionJobHandler>();

		await Task.WhenAll(
			new AppSentry.JobHandlers.PerMinuteCronJobHandler(logger, TimeProvider.System).Execute(_context),
			new AppSentry.JobHandlers.PerMinuteCronExceptionJobHandler(failingLogger, TimeProvider.System).Execute(_context));

		Assert.Contains("PerMinuteCronJobHandler", Assert.Single(logger.Messages));
		Assert.Contains("PerMinuteCronExceptionJobHandler", Assert.Single(failingLogger.Messages));
	}

	[Fact]
	public void Jobs_Stop_When_The_Scheduler_Cancels_Them()
	{
		_context.CancellationToken.Returns(new CancellationToken(canceled: true));

		AssertCanceled<AppCronSchedule.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));
		AssertCanceled<AppDisallowConcurrentExecution.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));
		AssertCanceled<AppDisallowConcurrentExecution.JobHandlers.PerSecondCronV2JobHandler>(logger => new(logger, TimeProvider.System));
		AssertCanceled<AppOpenTelemetry.JobHandlers.PerSecondCronJobHandler>(logger => new(logger, TimeProvider.System));
		AssertCanceled<AppSimpleSchedule.JobHandlers.PerSecondSimpleJobHandler>(logger => new(logger, TimeProvider.System));
	}

	/// <summary>The Sentry jobs report the failure instead of rethrowing, so a cancelled run completes at once.</summary>
	[Fact]
	public void AppSentry_Jobs_Stop_When_The_Scheduler_Cancels_Them()
	{
		_context.CancellationToken.Returns(new CancellationToken(canceled: true));

		Assert.True(new AppSentry.JobHandlers.PerMinuteCronJobHandler(
			new RecordingLogger<AppSentry.JobHandlers.PerMinuteCronJobHandler>(), TimeProvider.System).Execute(_context).IsCompletedSuccessfully);
		Assert.True(new AppSentry.JobHandlers.PerMinuteCronExceptionJobHandler(
			new RecordingLogger<AppSentry.JobHandlers.PerMinuteCronExceptionJobHandler>(), TimeProvider.System).Execute(_context).IsCompletedSuccessfully);
	}

	private void AssertCanceled<T>(Func<ILogger<T>, T> create) where T : IJob
		=> Assert.True(create(new RecordingLogger<T>()).Execute(_context).IsCanceled);

	/// <summary>The jobs simulate five seconds of work, which the test does not wait for.</summary>
	private void AssertStarted<T>(Func<ILogger<T>, T> create) where T : IJob
	{
		var logger = new RecordingLogger<T>();

		var execution = create(logger).Execute(_context);

		Assert.False(execution.IsCompleted);
		Assert.Single(logger.Messages);
	}
}
