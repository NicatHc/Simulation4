using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealSimulation4.DAL;
using RealSimulation4.Models;
using RealSimulation4.Utilities.Enums;
using RealSimulation4.Utilities.Extentions;
using RealSimulation4.ViewModels.Game;

namespace RealSimulation4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GameController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public GameController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Game> games = await _context.Games.ToListAsync();
            return View(games);
        }











        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]


        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }

            if(!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Type ERROR");
                return View();
            }

            if (!createVM.Photo.ValidateSize(3, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Size ERROR");
                return View();
            }

            Game game = new Game
            {
                Name = createVM.Name,
                Description = createVM.Description,
                Price = createVM.Price,
                OldPrice = createVM.OldPrice,
                Image=await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }




        public async Task<IActionResult> Detail (int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Game game = await _context.Games.FirstOrDefaultAsync(g=>g.Id==id);

            if (game == null) return NotFound();
            return View(game);
        }

        public async Task<IActionResult> Delete (int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Game game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();

            game.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Game game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();

            UpdateVM updateVM = new UpdateVM
            {
                Name = game.Name,
                Description = game.Description,
                Price = game.Price,
                OldPrice = game.OldPrice,
                Image = game.Image,
            };
            return View(updateVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null || id < 1) return BadRequest();

            Game game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();


            if (!ModelState.IsValid)
            {
                return View();
            }

            if(updateVM.Photo != null)
            {
                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Type ERROR");
                    return View();
                }

                if (!updateVM.Photo.ValidateSize(3, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "Size ERROR");
                    return View();
                }



                game.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                game.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");
            }

            game.Name = updateVM.Name;
            game.Description = updateVM.Description;
            game.Price = updateVM.Price;
            game.OldPrice = updateVM.OldPrice;

            
           




            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }


    }
}
