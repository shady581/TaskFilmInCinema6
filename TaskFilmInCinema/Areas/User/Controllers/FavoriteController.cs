using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;
using System.Linq;
using System.Linq.Expressions;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Favorite> _favoriteRepository;
        private readonly IRepository<Actor> _actorRepository;

        public FavoriteController(
            UserManager<ApplicationUser> userManager,
            IRepository<Favorite> favoriteRepository,
            IRepository<Actor> actorRepository)
        {
            _userManager = userManager;
            _favoriteRepository = favoriteRepository;
            _actorRepository = actorRepository;
        }

        // إضافة فيلم للمفضلة
        public async Task<IActionResult> AddToFavorite(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var exists = await _favoriteRepository.GetOneAsync(f => f.UserId == user.Id && f.MovieId == movieId);
            if (exists == null)
            {
                await _favoriteRepository.AddAsync(new Favorite
                {
                    UserId = user.Id,
                    MovieId = movieId
                });
                await _favoriteRepository.CommitAsync();
            }

            return RedirectToAction(nameof(MyFavorite));
        }

        // حذف فيلم من المفضلة
        public async Task<IActionResult> DeleteFromFavorite(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var exists = await _favoriteRepository.GetOneAsync(f => f.UserId == user.Id && f.MovieId == movieId);
            if (exists != null)
            {
                _favoriteRepository.Delete(exists);
                await _favoriteRepository.CommitAsync();
            }

            return RedirectToAction(nameof(MyFavorite));
        }

        // عرض المفضلة
        public async Task<IActionResult> MyFavorite()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var favorites = await _favoriteRepository.GetAsync(
                f => f.UserId == user.Id,
                includes: new Expression<Func<Favorite, object>>[]
                {
                    f => f.Movie,
                    f => f.Movie.Cinema,
                    f => f.Movie.Category,
                    f => f.Movie.MovieActors
                });

            // تحميل Actor لكل MovieActor يدوياً
            foreach (var fav in favorites)
            {
                foreach (var ma in fav.Movie.MovieActors)
                {
                    if (ma.Actor == null)
                    {
                        ma.Actor = await _actorRepository.GetOneAsync(a => a.MovieActors.Any(mov => mov == ma));
                    }
                }
            }

            var favoriteMovies = favorites.Select(f => f.Movie).ToList();
            return View(favoriteMovies);
        }
        public async Task<IActionResult> Pay(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // جلب الفيلم من المفضلة
            var favorite = await _favoriteRepository.GetOneAsync(f => f.UserId == user.Id && f.MovieId == movieId,
                includes: new Expression<Func<Favorite, object>>[]
                {
            f => f.Movie
                });

            if (favorite == null || favorite.Movie == null) return NotFound();

            var movie = favorite.Movie;

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "egp",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = movie.Name,
                        Description = movie.Description
                    },
                    UnitAmount = (long)(movie.Price * 100),
                },
                Quantity = 1
            }
        },
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/User/Favorite/PaymentSuccess?movieId={movieId}",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/User/Favorite/PaymentCancel?movieId={movieId}"
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public IActionResult PaymentSuccess(int movieId)
        {
            ViewBag.MovieId = movieId;
            return View();
        }

        public IActionResult PaymentCancel(int movieId)
        {
            ViewBag.MovieId = movieId;
            return View();
        }
    }
}