using Microsoft.AspNetCore.Mvc;

namespace SecondApp.MentorApp.Controllers;

public class HomeController : Controller
{


    public IActionResult Index()
    {
        return View();
    }

}
