using Microsoft.AspNetCore.Mvc;
using StepUp.Data;
using StepUp.Models;
using System.Text.Json;

namespace StepUp.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;
        private const string CartKey = "Cart";

        public CartController(AppDbContext db)
        {
            _db = db;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, string size, int quantity)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId && c.Size == size);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    ImageUrl = product.ImageUrl,
                    Size = size,
                    Quantity = quantity
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId, string size)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == productId && c.Size == size);
            SaveCart(cart);
            return RedirectToAction("Index");
        }
    }
}