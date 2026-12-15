using System.Text.Json;
using KoraPc.Web.Data.Repositories;
using KoraPc.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Controllers;

public class CartController : Controller
{
    private const string SessionKey = "kora.cart";

    private readonly IKoraRepository _repository;

    public CartController(IKoraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var cart = LoadCart();
        var products = await LoadCartProductsAsync(cart);

        ViewData["Title"] = "Cart";
        ViewData["Cart"] = cart;
        ViewData["TotalPrice"] = products.Sum(product => product.Price * cart[product.Id]);

        return View(products);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int categoryId)
    {
        var product = await _repository.GetProductAsync(productId);

        if (product is null || !product.InStock)
        {
            TempData["ErrorMessage"] = "This product is currently unavailable.";
            return RedirectToAction(nameof(BuilderController.Index), "Builder", new { categoryId });
        }

        var cart = LoadCart();
        cart[productId] = cart.TryGetValue(productId, out var count) ? count + 1 : 1;
        SaveCart(cart);

        return RedirectToAction(nameof(BuilderController.Index), "Builder", new { categoryId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = LoadCart();
        cart.Remove(productId);
        SaveCart(cart);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(SessionKey);

        return RedirectToAction(nameof(Index));
    }

    private Dictionary<int, int> LoadCart()
    {
        var cartJson = HttpContext.Session.GetString(SessionKey);

        if (string.IsNullOrWhiteSpace(cartJson))
        {
            return new Dictionary<int, int>();
        }

        return JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson)
            ?? new Dictionary<int, int>();
    }

    private void SaveCart(Dictionary<int, int> cart)
    {
        HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(cart));
    }

    private async Task<List<Product>> LoadCartProductsAsync(Dictionary<int, int> cart)
    {
        var products = new List<Product>();

        foreach (var productId in cart.Keys)
        {
            var product = await _repository.GetProductAsync(productId);
            if (product is not null)
            {
                products.Add(product);
            }
        }

        return products;
    }
}
