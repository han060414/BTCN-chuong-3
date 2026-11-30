using Microsoft.AspNetCore.Mvc;
namespace MovieStore.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Movies");
    public IActionResult Privacy() => View();
    public IActionResult Error() => View();
}
