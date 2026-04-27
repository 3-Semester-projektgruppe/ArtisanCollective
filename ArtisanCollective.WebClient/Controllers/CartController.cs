using System.Text.Json;
using ArtisanCollective.DataAccess.Model;
using Microsoft.AspNetCore.Mvc;

namespace ArtisanCollective.WebClient.Controllers;

public class CartController : Controller
{
    public IActionResult addToCart(Jewerly jewerly)
    {
        string? cartString = HttpContext.Session.GetString("cart");
        Cart cart;
        if (cartString == null)
        {
            cart = new Cart();
        }
        else
        {
            cart = JsonSerializer.Deserialize<Cart>(cartString);
        }
        decimal price; 
        price = jewerly.Prices.OrderByDescending(p => p.Date).First().Price;
        CartLine line = new CartLine(jewerly, 1, price );
        cart.Lines.Add(line); 
        HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
       return RedirectToAction("Index"); // skal ændres Til anonnece adresse når den bliver lavet
    }

    public IActionResult RemoveFromCart(int jewerlyId)
    {
        string? cartString = HttpContext.Session.GetString("cart");
        Cart cart;
        if (cartString == null)
        {
            cart = new Cart();
        }
        else
        {
            cart = JsonSerializer.Deserialize<Cart>(cartString);
        }

        cart.Lines.RemoveAll(line => line.Jewerly.JewerlyId == jewerlyId);
        HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
        return RedirectToAction("Index"); // skal ændres Til anonnece adresse når den bliver lavet
    }
    public IActionResult UpdateCart(int jewerlyId, int quantity)
    {
        string? cartString = HttpContext.Session.GetString("cart");
        Cart cart;
        if (cartString == null)
        {
            cart = new Cart();
        }
        else
        {
            cart = JsonSerializer.Deserialize<Cart>(cartString);
        }
        CartLine? line = cart.Lines.FirstOrDefault(line => line.Jewerly.JewerlyId == jewerlyId);
        if (line != null)
        {
            line.Quantity = quantity;
        }
        HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
        return RedirectToAction("Index"); // skal ændres Til anonnece adresse når den bliver lavet
    }
}