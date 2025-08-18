using Microsoft.AspNetCore.Mvc;
using SecondApp.Models;

namespace SecondApp.Controllers
{
    public class CarController : Controller
    {
        private List<Car> cars = new List<Car>
        {
            new Car {Id=1, Name="Camry", MadelId=1},
            new Car {Id =2, Name="Accord", MadelId=2},
            new Car {Id =3, Name="Focus", MadelId=3}
        };

        public IActionResult Index(int? madelId)
        {
            if(madelId is null)
            {
                return View(cars);
            }
            return View(cars.Where(c=>c.MadelId==madelId).ToList());
        }
        public IActionResult Detail(int id) 
        {
            var car = cars.FirstOrDefault(c => c.Id==id);
            if(car is null)
            {
                return NotFound();
            }
            return View(car);

        }
    }
}
