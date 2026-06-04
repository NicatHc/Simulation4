using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealSimulation4.DAL;
using RealSimulation4.Models;
using System.Diagnostics;

namespace RealSimulation4.Controllers
{
    public class HomeController : Controller
    {


        public readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Game> games = await _context.Games.ToListAsync();
            return View(games);
        }

    }
}
