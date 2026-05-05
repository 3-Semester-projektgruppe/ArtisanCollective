using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductAccess _productAccess;

        public ProductController(IProductAccess productAccess)
        {
            _productAccess = productAccess;
        }

        // GET: ProductController
        public async Task<ActionResult> Index()
        {
            IEnumerable<Product>? products = await _productAccess.GetProductsAsync();
            return View(products);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Product product)
        {
            try
            {
                await _productAccess.CreateProductAsync(product);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}