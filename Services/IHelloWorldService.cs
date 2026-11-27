namespace DotNetWebApp.Services;

public interface IHelloWorldService
{
    string GetDescription();

    string GetTitle(string? name);
}
