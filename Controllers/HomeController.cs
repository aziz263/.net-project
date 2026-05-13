using Microsoft.AspNetCore.Mvc;

namespace DabManager.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Privacy() => View();
}
