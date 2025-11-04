using Microsoft.AspNetCore.Mvc;
using UniversitasBackend.Services;

namespace UniversitasBackend.Controllers
{
    public class TestController : Controller
    {
        private readonly UserService _userService;

        public TestController(UserService userService)
        {
            _userService = userService;
        }

        // Akses: http://localhost:5139/Test/CheckDb
        public IActionResult CheckDb()
        {
            try
            {
                var users = _userService.Get();
                
                var result = "<h1>Database Test</h1>";
                result += $"<p>Total Users: {users.Count}</p>";
                result += "<hr>";
                
                foreach (var user in users)
                {
                    result += $"<div style='border:1px solid #ccc; padding:10px; margin:10px;'>";
                    result += $"<strong>ID:</strong> {user.Id}<br>";
                    result += $"<strong>Username:</strong> '{user.Username}' (Length: {user.Username?.Length ?? 0})<br>";
                    result += $"<strong>Password:</strong> '{user.Password}' (Length: {user.Password?.Length ?? 0})<br>";
                    result += $"<strong>Nama Lengkap:</strong> {user.NamaLengkap}<br>";
                    result += "</div>";
                }
                
                return Content(result, "text/html");
            }
            catch (Exception ex)
            {
                return Content($"<h1>ERROR</h1><p>{ex.Message}</p><pre>{ex.StackTrace}</pre>", "text/html");
            }
        }

        // Akses: http://localhost:5139/Test/TestLogin
        public IActionResult TestLogin()
        {
            try
            {
                // Test langsung dengan hardcoded values
                var user = _userService.Authenticate("admin123", "admin123");
                
                if (user != null)
                {
                    return Content($"<h1 style='color:green'>LOGIN BERHASIL!</h1><p>Username: {user.Username}</p><p>Nama: {user.NamaLengkap}</p>", "text/html");
                }
                else
                {
                    return Content("<h1 style='color:red'>LOGIN GAGAL!</h1><p>User tidak ditemukan atau password salah</p>", "text/html");
                }
            }
            catch (Exception ex)
            {
                return Content($"<h1>ERROR</h1><p>{ex.Message}</p><pre>{ex.StackTrace}</pre>", "text/html");
            }
        }
    }
}