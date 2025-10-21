using System.Drawing;
using CodeLab.TickerQ;
using CodeLab.TickerQ.Database;
using Microsoft.EntityFrameworkCore;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQ.Utilities;
using TickerQ.Utilities.Interfaces.Managers;
using TickerQ.Utilities.Models.Ticker;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TickerQContext>(optionsBuilder =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    optionsBuilder.UseNpgsql(connectionString);
});

//here we can configure TickerQ options

builder.Services.AddTickerQ(options =>
{
    options.AddOperationalStore<TickerQContext>(efOptions =>
    {
        efOptions.UseModelCustomizerForMigrations(); //this one is for migrations
        efOptions.CancelMissedTickersOnAppStart();
    });
    options.AddDashboard(dashOpt =>
    {
        dashOpt.BasePath = "/tickerq"; //here we can set the dashboard base path so we can access it
        dashOpt.EnableBasicAuth = true; //this is auth to log in into the application
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseTickerQ();

//here we are using tickerQ to define a job from a request
//here we are creating a time ticker -> time in the future
app.MapPost("/schedule", async (Point point, ITimeTickerManager<TimeTicker> timeTickerManager) =>
{
    //here we are creating a job programatically
    //we are using the WithObject job, that receives a request (Point object) and we are defining it to run from 10 seconds after the call is done
    await timeTickerManager.AddAsync(new TimeTicker
    {
        Request = TickerHelper.CreateTickerRequest(point),
        ExecutionTime = DateTime.Now.AddSeconds(10),
        Function = nameof(MyJobs.WithObject),
        Description = "Test with object from request",
        Retries = 3,
        RetryIntervals = [1,2,3]
    });
    
    return Results.Ok();
});

app.UseHttpsRedirection();

app.Run();