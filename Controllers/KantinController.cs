using Microsoft.AspNetCore.Mvc;
using UniversitasBackend.Models;

namespace UniversitasBackend.Controllers
{
    public class KantinController : Controller
    {
        // Temporary data - nanti ganti dengan database
        private static List<Menu> _menuList = new List<Menu>();
        private static List<CartItem> _cartItems = new List<CartItem>();

        public IActionResult Index()
        {
            return View(_menuList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Menu menu)
        {
            if (ModelState.IsValid)
            {
                menu.Id = _menuList.Count > 0 ? _menuList.Max(m => m.Id) + 1 : 1;
                _menuList.Add(menu);
                return RedirectToAction("Index");
            }
            return View(menu);
        }

        public IActionResult Edit(int id)
        {
            var menu = _menuList.FirstOrDefault(m => m.Id == id);
            if (menu == null)
            {
                return NotFound();
            }
            return View(menu);
        }

        [HttpPost]
        public IActionResult Edit(Menu menu)
        {
            if (ModelState.IsValid)
            {
                var existingMenu = _menuList.FirstOrDefault(m => m.Id == menu.Id);
                if (existingMenu != null)
                {
                    existingMenu.NamaMenu = menu.NamaMenu;
                    existingMenu.Kategori = menu.Kategori;
                    existingMenu.Deskripsi = menu.Deskripsi;
                    existingMenu.Harga = menu.Harga;
                    existingMenu.Stok = menu.Stok;
                    existingMenu.ImageUrl = menu.ImageUrl;
                }
                return RedirectToAction("Index");
            }
            return View(menu);
        }

        public IActionResult Delete(int id)
        {
            var menu = _menuList.FirstOrDefault(m => m.Id == id);
            if (menu == null)
            {
                return NotFound();
            }
            return View(menu);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var menu = _menuList.FirstOrDefault(m => m.Id == id);
            if (menu != null)
            {
                _menuList.Remove(menu);
            }
            return RedirectToAction("Index");
        }

        // Cart Methods
        public IActionResult Cart()
        {
            return View(_cartItems);
        }

        [HttpPost]
        public IActionResult AddToCart(int menuId, int jumlah = 1)
        {
            var menu = _menuList.FirstOrDefault(m => m.Id == menuId);
            if (menu == null || menu.Stok < jumlah)
            {
                return BadRequest("Menu tidak tersedia atau stok tidak cukup");
            }

            var existingItem = _cartItems.FirstOrDefault(c => c.MenuId == menuId);
            if (existingItem != null)
            {
                existingItem.Jumlah += jumlah;
            }
            else
            {
                var cartItem = new CartItem
                {
                    Id = _cartItems.Count > 0 ? _cartItems.Max(c => c.Id) + 1 : 1,
                    MenuId = menu.Id,
                    NamaMenu = menu.NamaMenu,
                    Kategori = menu.Kategori,
                    Harga = menu.Harga,
                    Jumlah = jumlah,
                    ImageUrl = menu.ImageUrl
                };
                _cartItems.Add(cartItem);
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult UpdateCartQuantity(int id, int jumlah)
        {
            var cartItem = _cartItems.FirstOrDefault(c => c.Id == id);
            if (cartItem != null && jumlah > 0)
            {
                cartItem.Jumlah = jumlah;
            }
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cartItem = _cartItems.FirstOrDefault(c => c.Id == id);
            if (cartItem != null)
            {
                _cartItems.Remove(cartItem);
            }
            return RedirectToAction("Cart");
        }

        public IActionResult ClearCart()
        {
            _cartItems.Clear();
            return RedirectToAction("Cart");
        }
    }
}