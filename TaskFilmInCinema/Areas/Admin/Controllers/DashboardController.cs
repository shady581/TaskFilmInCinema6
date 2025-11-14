using Microsoft.AspNetCore.Mvc;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<Actor> _actorRepository;
        private readonly IRepository<Cinema> _cinemaRepository;
        private readonly IRepository<Category> _categoryRepository;

        public DashboardController(
            IRepository<Movie> movieRepository,
            IRepository<Actor> actorRepository,
            IRepository<Cinema> cinemaRepository,
            IRepository<Category> categoryRepository)
        {
            _movieRepository = movieRepository;
            _actorRepository = actorRepository;
            _cinemaRepository = cinemaRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieRepository.GetAsync();
            var actors = await _actorRepository.GetAsync();
            var cinemas = await _cinemaRepository.GetAsync();
            var categories = await _categoryRepository.GetAsync();

            var stats = new
            {
                MoviesCount = movies.Count(),
                ActorsCount = actors.Count(),
                CinemasCount = cinemas.Count(),
                CategoriesCount = categories.Count()
            };

            ViewBag.Stats = stats;
            return View();
        }
    }
}