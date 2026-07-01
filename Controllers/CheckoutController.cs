using Microsoft.AspNetCore.Mvc;
using StepUp.Data;
using StepUp.Models;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace StepUp.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _db;
        private const string CartKey = "Cart";

        public CheckoutController(AppDbContext db)
        {
            _db = db;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        // Shows the checkout form
        public IActionResult Index()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty. Add items before checking out.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(i => i.Subtotal);
            return View(new CheckoutViewModel());
        }

        // Handles the form submission and saves the order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                ViewBag.Total = cart.Sum(i => i.Subtotal);
                return View("Index", model);
            }

            // Build the order
            var order = new Order
            {
                CustomerName = model.CustomerName,
                CustomerEmail = model.CustomerEmail,
                CustomerAddress = model.CustomerAddress,
                TotalAmount = cart.Sum(i => i.Subtotal),
                OrderDate = DateTime.Now,
                Status = "Pending",
                OrderItems = cart.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    Size = i.Size
                }).ToList()
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Clear the cart after successful order
            HttpContext.Session.Remove(CartKey);

            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        // Shows the order confirmation page
        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

         // Shows the order tracking search form
        public IActionResult Track()
        {
            return View();
        }

        // Looks up orders by email
        [HttpPost]
        public async Task<IActionResult> Track(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Please enter your email address.";
                return View();
            }

            var orders = await _db.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerEmail.ToLower() == email.ToLower())
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.Email = email;
            ViewBag.Orders = orders;
            return View();
        }
    }
}