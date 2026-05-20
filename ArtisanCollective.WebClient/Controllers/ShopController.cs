using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class ShopController : Controller
    {
        private readonly IShopLogic _shopLogic;

        public ShopController(IProductAccess productAccess)
        {
            _shopLogic = new ShopLogic(productAccess);
        }

        public async Task<ActionResult> Shop()
        {
            IEnumerable<Product>? products = await _shopLogic.GetAllProductsAsync();
            return View(products);
        }
    }
}