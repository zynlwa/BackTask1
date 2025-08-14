using Microsoft.AspNetCore.Mvc;
using SecondApp.Practice.Models;
using SecondApp.Practice.ViewModels;

namespace SecondApp.Practice.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Student student = new Student();
            student.Id = 1;
            student.Name= "Test";
            student.Email = "test@email.com";

            Group group = new Group();
            group.Id = 2;
            group.Name = "TestGr";

            HomewVm homewVm = new HomewVm 
            { 
                Student=student,
                Group=group
               
            };
            //ViewData,ViewBag,TempData
            ViewData["Message"] = "Welcome";
            ViewBag.WelcomeMessage = "This is ViewBAg";
            TempData["Message"] = "Hello tempData";
            ViewBag.Students = new List<Student>()
            {
                student,
                new Student {
                    Id=2,
                    Name="test3",
                    Email="tess@email.com"
                }

            };


           return View(homewVm);
            //return RedirectToAction("About","Home");
        }
        public IActionResult About()
        {
            //return Content("hello");
            return View();
        }
    }
}
