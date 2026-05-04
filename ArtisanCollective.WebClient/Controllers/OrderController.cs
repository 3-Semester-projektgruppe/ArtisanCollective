using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.WebClient.BusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderLogic _orderLogic;
        private readonly CartLogic _cartLogic; 
        public OrderController(IConfiguration inConfiguration, 
                               IHttpContextAccessor httpContextAccessor,
                               IJewelryAccess jewelryAccess)
        {
            _orderLogic = new OrderLogic(inConfiguration);
            _cartLogic = new CartLogic(httpContextAccessor, jewelryAccess);
        }


        // GET: OrderController
        public ActionResult Index()
        {
            return View();
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int productId, int customerId)
        {
            customerId = 1;
            bool wasOk = await _orderLogic.SaveOrderAsync(productId, customerId);
            if (wasOk)
            {
                return RedirectToAction(nameof(Confirmation));
            }
            else
            {
                return RedirectToAction(nameof(SoldOut));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout()
        {
            Order cart = _cartLogic.GetCart();

            if (cart.Lines == null || !cart.Lines.Any())
                return RedirectToAction("Index", "Cart");

            int customerId = 1; // Jeg var lige i tvivl med customer, så blev hard codet

            bool wasOk = await _orderLogic.SaveOrderAsync(cart, customerId);

            if (wasOk)
            {
                _cartLogic.ClearCart();
                return RedirectToAction(nameof(Confirmation));
            }

            return RedirectToAction(nameof(SoldOut));
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        
        // GET: OrderController/Confirmation
        public ActionResult Confirmation()
        {
            return View();
        }

        // GET: OrderController/Confirmation
        public ActionResult SoldOut()
        {
            return View();
        }
    }
}
