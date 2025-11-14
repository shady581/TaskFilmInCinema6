using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Linq.Expressions;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.User.Controllers
{
    [Area("User")]
    public class MoviesController : Controller
    {
        private readonly IRepository<Movie> _movieRepository;

        public MoviesController(IRepository<Movie> movieRepository)
        {
            _movieRepository = movieRepository;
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

            var ordered = movies.OrderBy(m => m.Date);
            return View(ordered);
        }

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieRepository.GetOneAsync(
                m => m.Mov_Id == id,
                includes: new Expression<Func<Movie, object>>[]
                {
                    m => m.Cinema,
                    m => m.Category,
                    m => m.MovieActors
                });

            if (movie == null) return NotFound();

            return View(movie);
        }
    }
}
    