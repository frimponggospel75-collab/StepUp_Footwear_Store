using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StepUp.Data;
using StepUp.Models;

namespace StepUp.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private const string AdminSessionKey = "IsAdminLoggedIn";
        private const string AdminPassword = "stepup@admin2024";

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        // Checks if admin is logged in
        private bool IsAuthenticated()
        {
            return HttpContext.Session.GetString(AdminSessionKey) == "true";
        }

        // ── LOGIN ──────────────────────────────────────────────
        // This is the secret entry point — no link points here
        // URL: /store-management-2024
        [Route("store-management-2024")]
        public IActionResult Login()
        {
            if (IsAuthenticated())
                return RedirectToAction("Products");
            return View();
        }

        [HttpPost]
        [Route("store-management-2024")]
        public IActionResult Login(string password)
        {
            if (password == AdminPassword)
            {
                HttpContext.Session.SetString(AdminSessionKey, "true");
                return RedirectToAction("Products");
            }

            ViewBag.Error = "Incorrect password. Try again.";
            return View();
        }

        // Logout
        [Route("admin/logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(AdminSessionKey);
            return RedirectToAction("Index", "Products");
        }

        // ── PRODUCTS ───────────────────────────────────────────
        [Route("admin/products")]
        public async Task<IActionResult> Products()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        [Route("admin/products/create")]
        public IActionResult Create()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            return View(new Product());
        }

        [HttpPost]
        [Route("admin/products/create")]
        public async Task<IActionResult> Create(Product product)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(product);

            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"'{product.Name}' was added successfully.";
            return RedirectToAction("Products");
        }

        [Route("admin/products/edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [Route("admin/products/edit/{id}")]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(product);

            product.Id = id;
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"'{product.Name}' was updated successfully.";
            return RedirectToAction("Products");
        }

        [HttpPost]
        [Route("admin/products/delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"'{product.Name}' was deleted.";
            }
            return RedirectToAction("Products");
        }

        // ── ORDERS ─────────────────────────────────────────────
        [Route("admin/orders")]
        public async Task<IActionResult> Orders()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            var orders = await _db.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        [Route("admin/orders/status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login");
            var order = await _db.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }
    }
}