
using ArtisanCollective.WebClient.Models;
using System.Text.Json;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic;

public class CartLogic
{
    private readonly IJewelryAccess _jewelryAccess;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CartCookieKey = "cart";

    public CartLogic(IHttpContextAccessor httpContextAccessor, IJewelryAccess jewelryAccess)
    {
        _httpContextAccessor = httpContextAccessor;
        _jewelryAccess = jewelryAccess;
    }

    public Order GetCart()
    {
        string? cartString = _httpContextAccessor.HttpContext?.Request.Cookies[CartCookieKey];
        return cartString != null ? JsonSerializer.Deserialize<Order>(cartString) ?? new Order(): new Order();
    }

    public async Task AddToCart(Jewelry jewelry)
    {
        Order cart = GetCart();
        OrderLine? existingLine = cart.Lines.FirstOrDefault(l => l.Jewelry.JewelryId == jewelry.JewelryId);

        if (existingLine != null)
        {
            IEnumerable<Jewelry>? jewelryFromApi = await _jewelryAccess.GetJewelryAsync(jewelry.JewelryId);
            Jewelry? jewelryWithPrice = jewelryFromApi?.FirstOrDefault();
        
            int maxQuantity = int.TryParse(jewelryWithPrice?.JewelryQuantity, out int qty) ? qty : 0;
        
            if (existingLine.Quantity < maxQuantity)
            {
                existingLine.Quantity++;
            }
        }
        else
        {
            IEnumerable<Jewelry>? jewelryFromApi = await _jewelryAccess.GetJewelryAsync(jewelry.JewelryId);
            Jewelry? jewelryWithPrice = jewelryFromApi?.FirstOrDefault();
            decimal price = jewelryWithPrice?.Price ?? 0;
            int maxQuantity = int.TryParse(jewelryWithPrice?.JewelryQuantity, out int qty) ? qty : 0;

            if (maxQuantity > 0)
            {
                cart.Lines.Add(new OrderLine(1, price, jewelry));
            }
        }

        SaveCart(cart);
    }

    public void RemoveFromCart(int jewelryId)
    {
        Order cart = GetCart();
        cart.Lines.RemoveAll(l => l.Jewelry.JewelryId == jewelryId);
        SaveCart(cart);
    }

    public async Task UpdateQuantity(int jewelryId, int quantity)
    {
        Order cart = GetCart();
        OrderLine? line = cart.Lines.FirstOrDefault(l => l.Jewelry.JewelryId == jewelryId);

        if (line != null)
        {
            IEnumerable<Jewelry>? jewelryFromApi = await _jewelryAccess.GetJewelryAsync(jewelryId);
            Jewelry? jewelryWithPrice = jewelryFromApi?.FirstOrDefault();
            int maxQuantity = int.TryParse(jewelryWithPrice?.JewelryQuantity, out int qty) ? qty : 0;

            if (quantity <= maxQuantity)
            {
                line.Quantity = quantity;
            }
            else
            {
                line.Quantity = maxQuantity;
            }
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