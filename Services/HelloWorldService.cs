namespace DotNetWebApp.Services;

public sealed class HelloWorldService : IHelloWorldService
{
    private readonly ILogger<HelloWorldService> _logger;

    public HelloWorldService(ILogger<HelloWorldService> logger)
    {
        _logger = logger;
    }

    public string GetDescription()
    {
        _logger.LogDebug("GetDescription called.");
        return ".NET + ASP.NET Core + Jenkins + Docker Example";
    }

    public string GetTitle(string? name)
    {
        _logger.LogDebug("GetTitle called for {Name}.", name);
        return string.IsNullOrEmpty(name) ? "Hello Docker" : $"Hello {name}";
    }
}
