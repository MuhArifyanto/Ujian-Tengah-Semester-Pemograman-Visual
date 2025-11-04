using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace UniversitasBackend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Arahkan otomatis ke dashboard
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Dashboard));
        }

        // Halaman utama dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        // Halaman tentang universitas
        [HttpGet]
        [Route("About")] // 🔹 route langsung /About
        public IActionResult About()
        {
            return View();
        }

        // Halaman privasi (opsional)
        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        // Menangani error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
