using ArtisanCollective.WebClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ArtisanCollective.WebClient.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult TermsOfTrade()
        {
            return View();
        }

        public IActionResult TermsOfUse()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Faq()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult LoginAs(string userType)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddHours(2),
                HttpOnly = true,
                IsEssential = true
            };

            switch (userType)
            {
                case "customer":
                    Response.Cookies.Append("UserId", "1", cookieOptions);
                    Response.Cookies.Append("UserType", "Customer", cookieOptions);
                    Response.Cookies.Append("UserName", "felle@fellemanden.dk", cookieOptions);
                    break;
                case "customer2":
                    Response.Cookies.Append("UserId", "2", cookieOptions);
                    Response.Cookies.Append("UserType", "Customer", cookieOptions);
                    Response.Cookies.Append("UserName", "daste@fellemanden.dk", cookieOptions);
                    break;
                case "seller":
                    Response.Cookies.Append("UserId", "3", cookieOptions);
                    Response.Cookies.Append("UserType", "Seller", cookieOptions);
                    Response.Cookies.Append("UserName", "Morten Sælger", cookieOptions);
                    break;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("UserType");
            Response.Cookies.Delete("UserName");
            return RedirectToAction("Index");
        }
    }
}
