using DotNetWebApp.Models;
using DotNetWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetWebApp.Controllers;

[Route("")]
public sealed class WelcomeController : Controller
{
    private readonly ILogger<WelcomeController> _logger;
    private readonly IHelloWorldService _helloWorldService;

    public WelcomeController(
        ILogger<WelcomeController> logger,
        IHelloWorldService helloWorldService)
    {
        _logger = logger;
        _helloWorldService = helloWorldService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        _logger.LogDebug("Index action executed.");
        return View(CreateViewModel(string.Empty));
    }

    [HttpGet("hello/{name}")]
    public IActionResult Hello(string name)
    {
        _logger.LogDebug("Hello action executed for {Name}.", name);
        return View("Index", CreateViewModel(name));
    }

    private WelcomeViewModel CreateViewModel(string name) => new()
    {
        Title = _helloWorldService.GetTitle(name),
        Message = _helloWorldService.GetDescription()
    };
}
