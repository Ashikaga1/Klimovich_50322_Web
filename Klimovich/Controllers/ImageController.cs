using Klimovich.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Klimovich.Controllers
{
    public class ImageController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ImageController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> GetAvatar()
        {
            if (User.Identity?.IsAuthenticated != true)
                return NotFound();

            var email = User.FindFirstValue(ClaimTypes.Email)
                        ?? User.Identity.Name;
            var user = await _userManager.FindByEmailAsync(email!);
            if (user == null)
                return NotFound();

            if (user.Avatar != null && user.Avatar.Length > 0)
                return File(user.Avatar, user.MimeType);

            // Fallback — общий аватар из wwwroot/Images
            var imagePath = Path.Combine("Images", "default-profile-picture.png");
            return File(imagePath, "image/png");
        }
    }
}