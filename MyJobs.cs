using System.Drawing;
using TickerQ.Utilities.Base;
using TickerQ.Utilities.Models;

namespace CodeLab.TickerQ;

//here we are going to create jobs with tickerQ
//in the dashboard we can run the jobs the way we want, 
public class MyJobs
{
    private readonly ILogger<MyJobs> _logger;
    
    public MyJobs(ILogger<MyJobs> logger)
    {
        _logger = logger;
    }
    
    //here we are defining a tickerQ job function that we will run in the console, there are other ways of running jobs like setting up some cron timer 
    [TickerFunction("CleanUpLogs")]
    public void CleanUpLogs()
    {
        _logger.LogInformation("Cleaning up logs");
    }
    
    //here we can pass an object to the job, we define a TickerFunctionContext and pass the type of object we want
    [TickerFunction("WithObject")]
    public void WithObject(TickerFunctionContext<Point> tickerContext)
    {
        _logger.LogInformation("Method called {Point}", tickerContext.Request);
    }
    
    //here we can pass cron expressions to define how often it will run
    // "*/1 * * * *" -> means every 1 minute
    [TickerFunction("CleanUpLogs2", "*/1 * * * *")]
    public void CleanUpLogs2()
    {
        _logger.LogInformation("Cleaning up logs");
    }
}