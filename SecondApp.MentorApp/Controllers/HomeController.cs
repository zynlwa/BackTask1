using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondApp.MentorApp.Data;
using SecondApp.MentorApp.ViewModels;
using System.Threading.Tasks;

namespace SecondApp.MentorApp.Controllers;

public class HomeController : Controller
{

    private readonly MentorAppDb _context;
    public HomeController(MentorAppDb context)
    {
        _context =context;
    }
    public async Task<IActionResult> Index()
    {
        var hero = await _context.Heroes.FirstOrDefaultAsync();
        if (hero == null)
            return NotFound("Not found");

        HomeVm homeVm = new HomeVm()
        {
            Hero = hero,
            WhyUses = await _context.WhyUses.ToListAsync(),
            Features = await _context.Features.ToListAsync()
        };
        return View(homeVm);
    }

}
