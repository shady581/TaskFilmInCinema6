using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;

namespace TaskFilmInCinema.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class BookingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IRepository<Movie> _movieRepository;

        public BookingController(
            UserManager<ApplicationUser> userManager,
            IRepository<Booking> bookingRepository,
            IRepository<Movie> movieRepository)
        {
            _userManager = userManager;
            _bookingRepository = bookingRepository;
            _movieRepository = movieRepository;
        }

        // صفحة إنشاء حجز
        public async Task<IActionResult> Create(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var movie = await _movieRepository.GetOneAsync(m => m.Mov_Id == movieId);
            if (movie == null) return NotFound();

            // إنشاء كائن جديد للحجز جاهز للملء
            var booking = new Booking
            {
                ApplicationUserId = user.Id,
                MovieId = movie.Mov_Id,
                MovieName = movie.Name,
                BookingDate = DateTime.Now
            };

            return View(booking);
        }

        // حفظ الحجز
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking model)
        {
            if (!ModelState.IsValid) return View(model);

            await _bookingRepository.AddAsync(model);
            await _bookingRepository.CommitAsync();

            TempData["success"] = "Booking created successfully!";
            return RedirectToAction("Index", "Movies", new { area = "User" });
        }
    }
}
