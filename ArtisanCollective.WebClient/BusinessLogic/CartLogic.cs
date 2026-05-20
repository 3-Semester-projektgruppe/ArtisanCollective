using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;
using System.Text.Json;

namespace ArtisanCollective.WebClient.BusinessLogic;

public class CartLogic :  ICartLogic
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IProductAccess _productAccess;
    private const string CartCookieKey = "cart";

    public CartLogic(IHttpContextAccessor httpContextAccessor, IProductAccess productAccess)
    {
        _httpContextAccessor = httpContextAccessor;
        _productAccess = productAccess;
    }

    public Order GetCart()
    {
        string? cartString = _httpContextAccessor.HttpContext?.Request.Cookies[CartCookieKey];
        return cartString != null ? JsonSerializer.Deserialize<Order>(cartString) ?? new Order() : new Order();
    }
    public async Task AddToCart(Product product)
    {
        Order cart = GetCart();
        OrderLine? existingLine = cart.OrderLines.FirstOrDefault(l => l.Product.ProductID == product.ProductID);

        if (existingLine != null)
        {
            existingLine.Quantity++;
        }
        else
        {
            IEnumerable<Product>? productFromApi = await _productAccess.GetProductsAsync(product.ProductID ?? 0);
            Product? productWithPrice = productFromApi?.FirstOrDefault();
            decimal price = productWithPrice?.Price ?? 0;
            cart.OrderLines.Add(new OrderLine(1, price, product));
        }

        SaveCart(cart);
    }

    public void RemoveFromCart(int productId)
    {
        Order cart = GetCart();
        cart.OrderLines.RemoveAll(l => l.Product.ProductID == productId);
        SaveCart(cart);
    }

    public async Task UpdateQuantity(int productId, int quantity)
    {
        Order cart = GetCart();
        OrderLine? line = cart.OrderLines.FirstOrDefault(l => l.Product.ProductID == productId);
    
        if (line != null)
        {
            bool inStock = await _productAccess.CheckStockAsync(productId, quantity);
            if (inStock)
            {
                line.Quantity = quantity;
            }
            else
            {
                IEnumerable<Product>? productFromApi = await _productAccess.GetProductsAsync(productId);
                Product? productWithMax = productFromApi?.FirstOrDefault();
                line.Quantity = productWithMax?.Quantity ?? 0;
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