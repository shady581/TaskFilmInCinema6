using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<Cinema> _cinemaRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Actor> _actorRepository;
        private readonly IRepository<MovieActor> _movieActorRepository;

        public MovieController(
            IRepository<Movie> movieRepository,
            IRepository<Cinema> cinemaRepository,
            IRepository<Category> categoryRepository,
            IRepository<Actor> actorRepository,
            IRepository<MovieActor> movieActorRepository)
        {
            _movieRepository = movieRepository;
            _cinemaRepository = cinemaRepository;
            _categoryRepository = categoryRepository;
            _actorRepository = actorRepository;
            _movieActorRepository = movieActorRepository;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieRepository.GetAsync(
                includes: new Expression<Func<Movie, object>>[]
                {
                    m => m.Cinema,
                    m => m.Category,
                    m => m.MovieActors
                });
            return View(movies);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Cinemas = await _cinemaRepository.GetAsync();
            ViewBag.Categories = await _categoryRepository.GetAsync();
            ViewBag.Actors = await _actorRepository.GetAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Movie movie, IFormFile MainImgFile, IFormFile SubImgFile, int[] SelectedActors)
        {
            if (MainImgFile != null && MainImgFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(MainImgFile.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await MainImgFile.CopyToAsync(stream);
                movie.MainImg = fileName;
            }

            if (SubImgFile != null && SubImgFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(SubImgFile.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await SubImgFile.CopyToAsync(stream);
                movie.SubImg = fileName;
            }

            await _movieRepository.AddAsync(movie);
            await _movieRepository.CommitAsync();

            if (SelectedActors != null)
            {
                foreach (var actId in SelectedActors)
                {
                    await _movieActorRepository.AddAsync(new MovieActor
                    {
                        Mov_Id = movie.Mov_Id,
                        Act_Id = actId
                    });
                }
                await _movieActorRepository.CommitAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieRepository.GetOneAsync(
                m => m.Mov_Id == id,
                includes: new Expression<Func<Movie, object>>[] { m => m.MovieActors });

            if (movie == null) return RedirectToAction("Index");

            ViewBag.Cinemas = await _cinemaRepository.GetAsync();
            ViewBag.Categories = await _categoryRepository.GetAsync();
            ViewBag.Actors = await _actorRepository.GetAsync();

            return View(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Movie movie, IFormFile MainImgFile, IFormFile SubImgFile, int[] SelectedActors)
        {
            var existingMovie = await _movieRepository.GetOneAsync(
                m => m.Mov_Id == movie.Mov_Id,
                includes: new Expression<Func<Movie, object>>[] { m => m.MovieActors });

            if (existingMovie == null) return RedirectToAction("Index");

            existingMovie.Name = movie.Name;
            existingMovie.Description = movie.Description;
            existingMovie.Price = movie.Price;
            existingMovie.Date = movie.Date;
            existingMovie.Status = movie.Status;
            existingMovie.CinemaId = movie.CinemaId;
            existingMovie.CategoryId = movie.CategoryId;

            if (MainImgFile != null && MainImgFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(MainImgFile.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await MainImgFile.CopyToAsync(stream);
                existingMovie.MainImg = fileName;
            }

            if (SubImgFile != null && SubImgFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(SubImgFile.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await SubImgFile.CopyToAsync(stream);
                existingMovie.SubImg = fileName;
            }

            existingMovie.MovieActors.Clear();
            if (SelectedActors != null)
            {
                foreach (var actId in SelectedActors)
                {
                    existingMovie.MovieActors.Add(new MovieActor { Act_Id = actId, Mov_Id = existingMovie.Mov_Id });
                }
            }

            _movieRepository.Update(existingMovie);
            await _movieRepository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieRepository.GetOneAsync(m => m.Mov_Id == id);
            if (movie == null) return RedirectToAction("Index");

            if (!string.IsNullOrEmpty(movie.MainImg))
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages", movie.MainImg);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            if (!string.IsNullOrEmpty(movie.SubImg))
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\MovieImages", movie.SubImg);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _movieRepository.Delete(movie);
            await _movieRepository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}