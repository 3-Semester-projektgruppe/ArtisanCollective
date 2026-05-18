using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class CartController : Controller
    {
        private readonly CartLogic _cartLogic;
        private readonly ProductLogic _productLogic;
        private readonly OrderLogic _orderLogic;

        public CartController(IHttpContextAccessor httpContextAccessor, IProductAccess productAccess, IConfiguration inConfiguration)
        {
            _cartLogic = new CartLogic(httpContextAccessor, productAccess);
            _productLogic = new ProductLogic(inConfiguration);
            _orderLogic = new OrderLogic(inConfiguration);
        }

        public ActionResult Index()
        {
            Order cart = _cartLogic.GetCart();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddToCart(Product product)
        {
            try
            {
                await _cartLogic.AddToCart(product);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromCart(int productId)
        {
            try
            {
                _cartLogic.RemoveFromCart(productId);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCart(int productId, int quantity)
        {
            try
            {
                await _cartLogic.UpdateQuantity(productId, quantity);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout()
        {
            string? cookieValue = HttpContext.Request.Cookies["cart"];
            System.Diagnostics.Debug.WriteLine($"Cookie: {cookieValue}");
            await Task.Delay(5000);
            try
            {
                
                Order cart = _cartLogic.GetCart();

                foreach (var line in cart.OrderLines)
                {
                    bool inStock = await _productLogic.CheckStockAsync(line.Product.ProductID ?? 0, line.Quantity);
                    if (!inStock)
                    {
                        return RedirectToAction("SoldOut", "Order");
                    }

                }
                foreach (var line in cart.OrderLines)
                {
                    System.Diagnostics.Debug.WriteLine($"ProductID: {line.Product?.ProductID}, Quantity: {line.Quantity}");
                }

                int customerId = int.TryParse(Request.Cookies["UserId"], out int id) ? id : 1;
                bool orderSaved = await _orderLogic.SaveOrderAsync(cart, customerId);
                if (!orderSaved)
                {
                    return RedirectToAction("SoldOut", "Order");
                }

                foreach (var line in cart.OrderLines)
                {
                    await _productLogic.ReduceStockAsync(line.Product.ProductID ?? 0, line.Quantity);
                }

                _cartLogic.ClearCart();
                return RedirectToAction("Confirmation", "Order");
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
    }
}