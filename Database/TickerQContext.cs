using Microsoft.EntityFrameworkCore;
using TickerQ.EntityFrameworkCore.Configurations;

namespace CodeLab.TickerQ.Database;

public class TickerQContext : DbContext
{
    public TickerQContext(DbContextOptions<TickerQContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //this is required for how tickerQ works
        //this one is for time based jobs, where you can set a specific time to run
        modelBuilder.ApplyConfiguration(new TimeTickerConfigurations());
        //this one is for interval based jobs, where you can set an interval to run, for exemple, every hour
        modelBuilder.ApplyConfiguration(new CronTickerConfigurations());

        modelBuilder.ApplyConfiguration(new CronTickerOccurrenceConfigurations());

        //modelBuilder.ApplyConfigurationsFromAssembly(typeof(TimeTickerConfigurations));
    }
}