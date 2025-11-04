using Microsoft.AspNetCore.Mvc;
using UniversitasBackend.Models;

namespace UniversitasBackend.Controllers
{
    public class ProfileController : Controller
    {
        // Temporary data - nanti ganti dengan database dan session
        private static UserProfile _currentUser = new UserProfile
        {
            Id = 1,
            Username = "admin",
            NamaLengkap = "Admin User",
            Email = "admin@universitas.ac.id",
            NoTelepon = "081234567890",
            Alamat = "Jl. Pendidikan No. 123, Jakarta",
            Role = "Administrator",
            Jabatan = "System Administrator",
            PhotoUrl = null, // Akan menggunakan default user.png
            TerakhirLogin = DateTime.Now,
            TotalTransaksi = 0,
            TotalPesanan = 0,
            BergabungSejak = "2024"
        };

        public IActionResult Index()
        {
            return View(_currentUser);
        }

        public IActionResult Edit(int id)
        {
            if (id != _currentUser.Id)
            {
                return NotFound();
            }
            return View(_currentUser);
        }

        [HttpPost]
        public IActionResult Edit(UserProfile profile)
        {
            if (ModelState.IsValid)
            {
                _currentUser.NamaLengkap = profile.NamaLengkap;
                _currentUser.Email = profile.Email;
                _currentUser.NoTelepon = profile.NoTelepon;
                _currentUser.Alamat = profile.Alamat;
                _currentUser.PhotoUrl = profile.PhotoUrl;
                
                TempData["SuccessMessage"] = "Profile berhasil diupdate!";
                return RedirectToAction("Index");
            }
            return View(profile);
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                TempData["ErrorMessage"] = "Password tidak boleh kosong!";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "Password baru dan konfirmasi tidak cocok!";
                return View();
            }

            // TODO: Implementasi perubahan password
            TempData["SuccessMessage"] = "Password berhasil diubah!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (id != _currentUser.Id)
            {
                return NotFound();
            }
            return View(_currentUser);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // TODO: Implementasi hapus akun dan logout
            TempData["SuccessMessage"] = "Akun berhasil dihapus!";
            return RedirectToAction("Login", "Account");
        }
    }
}