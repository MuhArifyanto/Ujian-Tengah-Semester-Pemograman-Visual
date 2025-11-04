using Microsoft.AspNetCore.Mvc;
using UniversitasBackend.Models;

namespace UniversitasBackend.Controllers
{
    public class JurusanController : Controller
    {
        // Temporary data - nanti ganti dengan database
        private static List<Jurusan> _jurusanList = new List<Jurusan>();

        public IActionResult Index()
        {
            return View(_jurusanList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Jurusan jurusan)
        {
            if (ModelState.IsValid)
            {
                jurusan.Id = _jurusanList.Count > 0 ? _jurusanList.Max(j => j.Id) + 1 : 1;
                _jurusanList.Add(jurusan);
                return RedirectToAction("Index");
            }
            return View(jurusan);
        }

        public IActionResult Details(int id)
        {
            var jurusan = _jurusanList.FirstOrDefault(j => j.Id == id);
            if (jurusan == null)
            {
                return NotFound();
            }
            return View(jurusan);
        }

        public IActionResult Edit(int id)
        {
            var jurusan = _jurusanList.FirstOrDefault(j => j.Id == id);
            if (jurusan == null)
            {
                return NotFound();
            }
            return View(jurusan);
        }

        [HttpPost]
        public IActionResult Edit(Jurusan jurusan)
        {
            if (ModelState.IsValid)
            {
                var existingJurusan = _jurusanList.FirstOrDefault(j => j.Id == jurusan.Id);
                if (existingJurusan != null)
                {
                    existingJurusan.KodeJurusan = jurusan.KodeJurusan;
                    existingJurusan.NamaJurusan = jurusan.NamaJurusan;
                    existingJurusan.Fakultas = jurusan.Fakultas;
                    existingJurusan.KetuaJurusan = jurusan.KetuaJurusan;
                    existingJurusan.JumlahMahasiswa = jurusan.JumlahMahasiswa;
                    existingJurusan.Deskripsi = jurusan.Deskripsi;
                }
                return RedirectToAction("Index");
            }
            return View(jurusan);
        }

        public IActionResult Delete(int id)
        {
            var jurusan = _jurusanList.FirstOrDefault(j => j.Id == id);
            if (jurusan == null)
            {
                return NotFound();
            }
            return View(jurusan);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var jurusan = _jurusanList.FirstOrDefault(j => j.Id == id);
            if (jurusan != null)
            {
                _jurusanList.Remove(jurusan);
            }
            return RedirectToAction("Index");
        }
    }
}