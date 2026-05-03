using ArtisanCollective.WebClient.BusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ArtisanCollective.WebClient.Models;
namespace ArtisanCollective.WebClient.Controllers
{
    public class SellerController : Controller
    {
        private readonly SellerLogic _sellerLogic;

        public SellerController(IConfiguration inConfiguration)
        {
            _sellerLogic = new SellerLogic(inConfiguration);
        }
        // GET: SellerController
        public ActionResult Index()
        {
            return View();
        }

        // GET: SellerController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SellerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SellerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Seller newseller)
        {
            bool wasOk = await _sellerLogic.CreateSellerAsync(newseller);
            if (wasOk)
            {
                
            }

            /*
             * get bruger info fra form-kasser
             * 
             * _sellerLogic opret Seller -> API
             * 
             * send seller objekt til RestAPI
             * 
             * vent på svar fra API
             * 
             * redirect til confirmation side
             * 
             * 
             * 
             */
            _sellerLogic.CreateSellerAsync(seller);

            try
            {
               
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: SellerController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: SellerController/Edit/5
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

        // GET: SellerController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SellerController/Delete/5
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
    }
}
