using Microsoft.AspNetCore.Mvc;
using UniversitasBackend.Services;
using UniversitasBackend.Models;

namespace UniversitasBackend.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(UserService userService, ILogger<LoginController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // menampilkan halaman login.cshtml
        }

        [HttpPost]
        public IActionResult Index(User loginRequest)
        {
            _logger.LogInformation("=== LOGIN FORM SUBMITTED ===");
            _logger.LogInformation($"Received Username: '{loginRequest.Username}' (Length: {loginRequest.Username?.Length ?? 0})");
            _logger.LogInformation($"Received Password: '{loginRequest.Password}' (Length: {loginRequest.Password?.Length ?? 0})");

            if (string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
            {
                _logger.LogWarning("Username atau Password kosong!");
                ViewBag.Error = "Username dan Password wajib diisi.";
                return View();
            }

            // Trim input
            var username = loginRequest.Username.Trim();
            var password = loginRequest.Password.Trim();

            _logger.LogInformation($"Trimmed Username: '{username}' (Length: {username.Length})");
            _logger.LogInformation($"Trimmed Password: '{password}' (Length: {password.Length})");

            var user = _userService.Authenticate(username, password);
            
            if (user == null)
            {
                _logger.LogWarning("Authentication FAILED!");
                ViewBag.Error = "Username atau password salah.";
                return View();
            }

            _logger.LogInformation($"Authentication SUCCESS! User: {user.Username}");

            // Simpan sesi login
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("NamaLengkap", user.NamaLengkap ?? "");

            _logger.LogInformation("Session created, redirecting to Mahasiswa");

            // Redirect ke halaman utama
            return RedirectToAction("Index", "Mahasiswa");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}