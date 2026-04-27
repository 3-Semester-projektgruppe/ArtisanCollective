
using ArtisanCollective.WebClient.Models;
using System.Text.Json; 

namespace ArtisanCollective.WebClient.BusinessLogic;

public class CartLogic
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CartCookieKey = "cart";

    public CartLogic(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Order GetCart()
    {
        string? cartString = _httpContextAccessor.HttpContext?.Request.Cookies[CartCookieKey];
        return cartString != null ? JsonSerializer.Deserialize<Order>(cartString) ?? new Order(): new Order();
    }

    public void AddToCart(Jewelry jewelry, decimal price)
    {
        Order cart = GetCart();
        OrderLine? existingLine = cart.Lines.FirstOrDefault(l => l.Jewelry.JewelryId == jewelry.JewelryId);
        if (existingLine != null)
        {
        existingLine.Quantity++;
        }
        else
        {
            cart.Lines.Add(new OrderLine(1, price, jewelry));
        }

        SaveCart(cart);
    }

    public void RemoveFromCart(int jewelryId)
    {
        Order cart = GetCart();
        cart.Lines.RemoveAll(l => l.Jewelry.JewelryId == jewelryId);
        SaveCart(cart);
    }

    public void UpdateQuantity(int jewelryId, int quantity)
    {
        Order cart = GetCart();
        OrderLine? line = cart.Lines.FirstOrDefault(l => l.Jewelry.JewelryId == jewelryId);

        if (line != null)
        {
            line.Quantity = quantity;
        }

        SaveCart(cart);
    }
    public void ClearCart()
    {
        _httpContextAccessor.HttpContext?.Response.Cookies.Delete(CartCookieKey);
    }
    private void SaveCart(Order cart)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddHours(1),
            HttpOnly = true
        };
        _httpContextAccessor.HttpContext?.Response.Cookies.Append(CartCookieKey, JsonSerializer.Serialize(cart), options);
    }

}