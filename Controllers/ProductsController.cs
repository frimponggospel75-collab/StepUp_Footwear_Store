using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StepUp.Data;

namespace StepUp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        // ASP.NET automatically gives us the database when we ask for it here
        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // Shows the product listing page
        // ?category=Running  or  ?search=nike  can be added to the URL to filter
        public async Task<IActionResult> Index(string? category, string? search)
        {
            var products = _db.Products.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                products = products.Where(p => p.Category == category);

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            // Get the distinct list of categories for the filter buttons
            ViewBag.Categories = await _db.Products.Select(p => p.Category).Distinct().ToListAsync();
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSearch = search;

            return View(await products.ToListAsync());
        }

        // Shows a single product's detail page
        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}