using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductLogic _productLogic;

        public ProductController(IConfiguration inConfiguration)
        {
            _productLogic = new ProductLogic(inConfiguration);
        }

        // GET: ProductController
        public async Task<ActionResult> Index()
        {
            IEnumerable<Product>? products = await _productLogic.GetProductsAsync();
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
                await _productLogic.CreateProductsAsync(product);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult>? ReduceStockAsync(int productId, int quantity)
        {
            try
            {
                bool result = await _productLogic.ReduceStockAsync(productId, quantity);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                    
                }

                return View("SoldOut");

            }
            catch
            {
                return View();
            }
            
        }
        [HttpGet]
        public async Task<ActionResult> CheckStock(int productId, int quantity)
        {
            bool inStock = await _productLogic.CheckStockAsync(productId, quantity);
            return Json(inStock);
        }




    }
}