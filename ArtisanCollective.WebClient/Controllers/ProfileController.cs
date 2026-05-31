using ArtisanCollective.WebClient.BusinessLogic;
using ArtisanCollective.WebClient.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers;

public class ProfileController : Controller
{
    private readonly OrderLogic _orderLogic;
    private readonly ProductLogic _productLogic;

    public ProfileController(IConfiguration inConfiguration)
    {
        _orderLogic = new OrderLogic(inConfiguration);
        _productLogic = new ProductLogic(inConfiguration);
    }

    // GET: /Profile/CustomerOrders
    public async Task<IActionResult> CustomerOrders()
    {
        string? userIdString = Request.Cookies["UserId"];
        if (string.IsNullOrEmpty(userIdString))
            return RedirectToAction("Index", "Home");

        int customerId = int.Parse(userIdString);
        IEnumerable<Order>? orders = await _orderLogic.GetOrdersByCustomerIdAsync(customerId);
        return View(orders ?? new List<Order>());
    }

    // GET: /Profile/SellerProfile
    public async Task<IActionResult> SellerProfile()
    {
        string? userIdString = Request.Cookies["UserId"];
        if (string.IsNullOrEmpty(userIdString))
            return RedirectToAction("Index", "Home");

        IEnumerable<Product>? products = await _productLogic.GetProductsAsync();
        return View(products ?? new List<Product>());
    }

    // GET: /Profile/SellerOrders
    public async Task<IActionResult> SellerOrders()
    {
        string? userIdString = Request.Cookies["UserId"];
        if (string.IsNullOrEmpty(userIdString))
            return RedirectToAction("Index", "Home");

        int sellerId = int.Parse(userIdString);
        IEnumerable<Order>? orders = await _orderLogic.GetOrdersBySellerIdAsync(sellerId);
        return View(orders ?? new List<Order>());
    }
}