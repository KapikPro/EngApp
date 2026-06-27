namespace EngApp.Controller;

public class AppInitService(IConfiguration configuration) : IHostedService
{
    private readonly IConfiguration _configuration = configuration;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        string? path = _configuration["AppSettings:path"];
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Путь к файлу не найден в appsettings.json");
            return Task.CompletedTask;
        }

        FileInfo fileInfo = new FileInfo(path);
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}