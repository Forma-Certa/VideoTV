namespace FormaOS.Modulo.VideoTV.Infrastructure.Inbox;
internal sealed class ConfigureProcessInboxJob(IOptions<InboxOptions> options)
    : IConfigureOptions<QuartzOptions>
{
    private readonly InboxOptions _outboxOptions = options.Value;

    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessInboxJob).FullName!;

        options
            .AddJob<ProcessInboxJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_outboxOptions.IntervalInSeconds).RepeatForever()));
    }
}
