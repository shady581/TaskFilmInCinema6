using Microsoft.AspNetCore.Mvc;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ActorController : Controller
    {
        private readonly IRepository<Actor> _actorRepository;

        public ActorController(IRepository<Actor> actorRepository)
        {
            _actorRepository = actorRepository;
        }

        public async Task<IActionResult> Index()
        {
            var actors = await _actorRepository.GetAsync();
            return View(actors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Actor actor, IFormFile ImgFile)
        {
            if (ImgFile is not null && ImgFile.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\ActorsImg");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImgFile.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    ImgFile.CopyTo(stream);
                }

                actor.Img = "/ActorsImg/" + fileName;
            }

            await _actorRepository.AddAsync(actor);
            await _actorRepository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _actorRepository.GetOneAsync(a => a.Act_Id == id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Actor actor, IFormFile ImgFile)
        {
            if (ImgFile is not null && ImgFile.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\ActorsImg");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImgFile.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    ImgFile.CopyTo(stream);
                }

                actor.Img = "/ActorsImg/" + fileName;
            }

            _actorRepository.Update(actor);
            await _actorRepository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _actorRepository.GetOneAsync(a => a.Act_Id == id);

            if (actor is null)
                return RedirectToAction("NotFoundPage", "Home");

            if (!string.IsNullOrEmpty(actor.Img))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\ActorsImg", Path.GetFileName(actor.Img));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _actorRepository.Delete(actor);
            await _actorRepository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}