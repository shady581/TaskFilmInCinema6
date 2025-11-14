using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.ViewModel; // ✅ ده مهم جدًا

namespace TaskFilmInCinema.Areas.Identity.Controllers // ✅ namespace الصحيح
{
    [Area("Identity")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return NotFound();

            var userVM = new ApplicationUserVM()
            {
                FullName = $"{user.FirstName} {user.LastName}",
                Address = user.Address,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return View(userVM);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(ApplicationUserVM applicationUserVM)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return NotFound();

            var names = applicationUserVM.FullName.Split(" ");

            user.PhoneNumber = applicationUserVM.PhoneNumber;
            user.Address = applicationUserVM.Address;
            user.FirstName = names[0];
            user.LastName = names.Length > 1 ? names[1] : "";

            await _userManager.UpdateAsync(user);

            TempData["success-notification"] = "Update Profile";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(ApplicationUserVM applicationUserVM)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(applicationUserVM.CurrentPassword) ||
                string.IsNullOrWhiteSpace(applicationUserVM.NewPassword))
            {
                TempData["error-notification"] = "Must have a CurrentPassword & NewPassword value";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.ChangePasswordAsync(user, applicationUserVM.CurrentPassword, applicationUserVM.NewPassword);

            if (!result.Succeeded)
            {
                TempData["error-notification"] =
                    string.Join(", ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["success-notification"] = "Update Password";
            return RedirectToAction(nameof(Index));
        }
    }
}