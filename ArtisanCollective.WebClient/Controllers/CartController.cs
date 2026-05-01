using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class CartController : Controller
    {
        private readonly CartLogic _cartLogic;

        public CartController(IHttpContextAccessor httpContextAccessor)
        {
            _cartLogic = new CartLogic(httpContextAccessor);
        }

        // GET: CartController
        public ActionResult Index()
        {
            Order cart = _cartLogic.GetCart();
            return View(cart);
        }

        // POST: CartController/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCart(Jewelry jewelry, decimal price)
        {
            try
            {
                _cartLogic.AddToCart(jewelry, price);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // POST: CartController/RemoveFromCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromCart(int jewelryId)
        {
            try
            {
                _cartLogic.RemoveFromCart(jewelryId);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // POST: CartController/UpdateCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCart(int jewelryId, int quantity)
        {
            try
            {
                _cartLogic.UpdateQuantity(jewelryId, quantity);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // POST: CartController/ClearCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearCart()
        {
            try
            {
                _cartLogic.ClearCart();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}