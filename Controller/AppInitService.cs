namespace EngApp.Controller;

public class AppInitService(IConfiguration configuration, IHostEnvironment env) : IHostedService
{
    private readonly IConfiguration _configuration = configuration;
    private readonly IHostEnvironment _env = env;
    public Task StartAsync(CancellationToken cancellationToken)
    {
        string? relativePath = _configuration["FilePath"];
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            Console.WriteLine("Путь к файлу не найден в appsettings.json");
            return Task.CompletedTask;
        }
        
        string absolutePath = Path.Combine(_env.ContentRootPath, relativePath);
        FileInfo fileInfo = new FileInfo(absolutePath);
        Console.WriteLine($"Ищем файл по универсальному пути: {fileInfo.FullName}");
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}