

namespace Micro.Auth.Test;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var HC = new HttpClient()
        {
            BaseAddress = new Uri(Environment.GetEnvironmentVariable("services__micro-auth__http__0")!)
        };
        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Auth running: {Status}", HC.Send(new HttpRequestMessage(HttpMethod.Get, "/")).StatusCode);
            }
            await Task.Delay(60000, stoppingToken);
        }
    }
}

public record TestUser(string username, string password, bool IsTrue);
