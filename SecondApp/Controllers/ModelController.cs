using Microsoft.AspNetCore.Mvc;
using SecondApp.Models;
namespace SecondApp.Controllers
{
    public class ModelController : Controller
    {
        private List<Madel> models = new List<Madel>
        {
            new Madel { Id=1,Name="Corolla",MarkaId=1},
            new Madel { Id = 2, Name = "Civic", MarkaId = 2 },
            new Madel { Id = 3, Name = "Ford", MarkaId = 3 }
        };

        public IActionResult Index(int? markaId)
        {
            if(markaId is null)
            {
                return View(models);
            }
           
            return View(models.Where(m=>markaId==m.MarkaId).ToList());
        }
    }
}
