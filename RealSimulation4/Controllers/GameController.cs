using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealSimulation4.DAL;
using RealSimulation4.Models;

namespace RealSimulation4.Controllers
{
    public class GameController : Controller
    {
        public readonly AppDbContext _context;

        public GameController(AppDbContext context)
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
