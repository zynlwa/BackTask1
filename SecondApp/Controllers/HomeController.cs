using Microsoft.AspNetCore.Mvc;
using SecondApp.Models;
using System.Diagnostics;

namespace SecondApp.Controllers
{
    public class HomeController : Controller
    {
        public List<Marka> markas = new List<Marka>()
        {
           new Marka{ Id=1, Name="Toyota"},
           new Marka{ Id=2, Name="Honda" },
            new Marka{ Id=2, Name="Ford" }

        };

        public IActionResult Index()
        {
            return View(markas);
        }

      
    }
}
