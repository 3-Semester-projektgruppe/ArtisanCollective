using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class SellerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
    }
}
