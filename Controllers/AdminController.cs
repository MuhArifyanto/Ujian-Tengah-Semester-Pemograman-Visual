using Microsoft.AspNetCore.Mvc;

namespace UniversitasBackend.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Logout()
        {
            // Clear session if you're using sessions
            // HttpContext.Session.Clear();
            
            // Clear authentication cookie if you're using auth
            // await HttpContext.SignOutAsync();
            
            return View();
        }

        [HttpPost]
        public IActionResult LogoutConfirm()
        {
            // Clear all authentication data
            HttpContext.Session.Clear();
            
            // Redirect to home or login page
            return RedirectToAction("Dashboard", "Home");
        }
    }
}