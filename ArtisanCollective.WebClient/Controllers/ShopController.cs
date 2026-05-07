using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class ShopController : Controller
    {
        private readonly ShopLogic _shopLogic;

        public ShopController(IJewelryAccess jewelryAccess)
        {
            _shopLogic = new ShopLogic(jewelryAccess);
        }

        public async Task<ActionResult> Shop()
        {
            IEnumerable<Jewelry>? jewelries = await _shopLogic.GetAllJewelriesAsync();
            return View(jewelries);
        }
    }
}