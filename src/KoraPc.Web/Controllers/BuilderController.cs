using System.Text.Json;
using KoraPc.Web.Data.Repositories;
using KoraPc.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace KoraPc.Web.Controllers;

public class BuilderController : Controller
{
    private const string SessionKey = "kora.build";

    private readonly IKoraRepository _repository;

    public BuilderController(IKoraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index(int categoryId = 1)
    {
        var selection = LoadSelection();
        var selectedProducts = await LoadSelectedProductsAsync(selection);

        ViewData["Title"] = "Configurator";
        ViewData["CategoryId"] = categoryId;
        ViewData["SelectedCount"] = selectedProducts.Count;
        ViewData["TotalPrice"] = selectedProducts.Sum(product => product.Price);
        ViewData["Selection"] = selection;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Select(int productId)
    {
        var product = await _repository.GetProductAsync(productId);

        if (product is null || !product.InStock)
        {
            TempData["ErrorMessage"] = "This product is currently unavailable.";
            return RedirectToAction(nameof(Index), new { categoryId = product?.CategoryId ?? 1 });
        }

        var selection = LoadSelection();
        selection[product.CategoryId] = product.Id;
        SaveSelection(selection);

        return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int categoryId)
    {
        var selection = LoadSelection();
        selection.Remove(categoryId);
        SaveSelection(selection);

        return RedirectToAction(nameof(Index), new { categoryId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        HttpContext.Session.Remove(SessionKey);

        return RedirectToAction(nameof(Index));
    }

    private Dictionary<int, int> LoadSelection()
    {
        var selectionJson = HttpContext.Session.GetString(SessionKey);

        if (string.IsNullOrWhiteSpace(selectionJson))
        {
            return new Dictionary<int, int>();
        }

        return JsonSerializer.Deserialize<Dictionary<int, int>>(selectionJson)
            ?? new Dictionary<int, int>();
    }

    private void SaveSelection(Dictionary<int, int> selection)
    {
        HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(selection));
    }

    private async Task<List<Product>> LoadSelectedProductsAsync(Dictionary<int, int> selection)
    {

        var products = await _repository.GetProductAsync(selection.Values.Select(x=>x).ToList());
        
        return products;
    }
}