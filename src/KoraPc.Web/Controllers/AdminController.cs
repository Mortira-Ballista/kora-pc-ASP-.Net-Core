using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

using KoraPc.Web.Models;
using KoraPc.Web.Data.Repositories;

namespace KoraPc.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly IKoraRepository _koraRepository; 

        public AdminController(IKoraRepository koraRepository)
        {
            _koraRepository = koraRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? categoryId)// list of products in the category, if found by id
        {
            var categories = await _koraRepository.GetCategoriesAsync();// load the categories list

            if (categories.Count == 0)
            {
                ViewBag.Categories = categories;
                ViewBag.CategoryName = null;
                return View(new List<Product>());
            }

            Category? category;

            if (categoryId is null or <= 0)
            {
                category = categories[0];
            }
            else
            {
                category = categories.FirstOrDefault(c => c.Id == categoryId);
                if (category == null)
                {
                    return NotFound($"Category with ID {categoryId} not found");
                }
            }

            var products = await _koraRepository.GetProductsByCategoryAsync(category.Id);

            ViewBag.Categories = categories;
            ViewBag.CategoryName = category.Name;

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? query) // search for products
        {
            ViewBag.SearchQuery = query;

            var products = await _koraRepository.SearchProductsAsync(query ?? string.Empty);
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create (int? categoryId = null)
        {
            var categories = await _koraRepository.GetCategoriesAsync();

            ViewBag.Categories = new SelectList(categories,"Id","Name",categoryId);

            var model = new ProductFormPage
            {
                CategoryId = categoryId ?? categories.FirstOrDefault()?.Id ?? 0
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]// 2. CSRF protection: [ValidateAntiForgeryToken] is required for every data-changing POST (forms get the token via Tag Helpers).
        public async Task<IActionResult> Create(ProductFormPage page)
        {
            // 1. Process and validate the uploaded photo (if any)
            (byte[] bytes, string contentType)? photoData = null;

            if (page.Photo != null && page.Photo.Length > 0)
            {
                photoData = await ProcessPhotoAsync(page.Photo);
                if (photoData == null)
                {
                    ModelState.AddModelError(nameof(page.Photo), "Only JPEG and PNG files up to 2 MB are allowed.");
                }
            }
            
            if(!ModelState.IsValid)// model validation
            {
                var categories = await _koraRepository.GetCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", page.CategoryId);
                return View(page);
            }

            // map the form to a Product entity
            var product = new Product
            {
                Name = page.Name,
                Brand = page.Brand,
                Description = page.Description,
                Price = page.Price,
                CategoryId = page.CategoryId,
                InStock = page.InStock,
                Socket = page.Socket,
                MemoryType = page.MemoryType,
                FormFactor = page.FormFactor,
                StorageType = page.StorageType,
                Wattage = page.Wattage,
                RecommendedPsuWattage = page.RecommendedPsuWattage,
                PowerRequirement = page.PowerRequirement,
                PhotoBytes = photoData?.bytes,
                PhotoContentType = photoData?.contentType
            };

            await _koraRepository.AddProductAsync(product);// save to the database
            return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
        }

        private static async Task<(byte[] bytes, string contentType)?> ProcessPhotoAsync(IFormFile photo)
        {
            const int maxBytes = 2 * 1024 * 1024;

            if (photo.Length > maxBytes)
            {
                return null;
            }

            var contentType = photo.ContentType?.ToLowerInvariant();
            if (contentType is not ("image/jpeg" or "image/png"))
            {
                return null;
            }

            using var memoryStream = new MemoryStream();
            await photo.CopyToAsync(memoryStream);

            return (memoryStream.ToArray(), contentType);
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int id)
        {
            if (id <=0)
            {
                return BadRequest("Invalid product id.");
            }

            // load the product for editing
            var product = await _koraRepository.GetProductAsync(id);
            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            // load categories
            var categories = await _koraRepository.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories,"Id","Name",product.CategoryId);

            // photo handling
            if (product.PhotoBytes != null && product.PhotoBytes.Length > 0)
            {
                var contentType = string.IsNullOrWhiteSpace(product.PhotoContentType) 
                    ? "image/png" 
                    : product.PhotoContentType;

                string base64Data = Convert.ToBase64String(product.PhotoBytes);
                ViewBag.ImageDataUrl = $"data:{contentType};base64,{base64Data}";
            }
            // fill the view model with current product data
            var page = new ProductFormPage
            {
                Id = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                InStock = product.InStock,
                Socket = product.Socket,
                MemoryType = product.MemoryType,
                FormFactor = product.FormFactor,
                StorageType = product.StorageType,
                Wattage = product.Wattage,
                RecommendedPsuWattage = product.RecommendedPsuWattage,
                PowerRequirement = product.PowerRequirement
            };

            return View(page);
        }

        // POST: /Admin/Edit/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(ProductFormPage page)
{
    if (page.Id is not int productId || productId <= 0)
    {
        return BadRequest("Invalid product ID.");
    }

    // 1. Load the current product (needed for update and to restore the old photo on validation errors)
    var product = await _koraRepository.GetProductAsync(productId);
    if (product == null)
    {
        return NotFound($"Product with ID {productId} not found.");
    }

    // 2. Validate the new photo, if any
    (byte[] bytes, string contentType)? newPhotoData = null;
    if (page.Photo != null && page.Photo.Length > 0)
    {
        newPhotoData = await ProcessPhotoAsync(page.Photo);
    }

    // 3. Validate the model (including errors from ProcessPhotoAsync)
    if (!ModelState.IsValid)
    {
        // restore the categories list
        var categories = await _koraRepository.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", page.CategoryId);

        // restore the current photo preview so it is not lost on validation errors
        if (product.PhotoBytes != null && product.PhotoBytes.Length > 0)
        {
            var contentType = string.IsNullOrWhiteSpace(product.PhotoContentType) 
                ? "image/png" 
                : product.PhotoContentType;

            string base64Data = Convert.ToBase64String(product.PhotoBytes);
            ViewBag.ImageDataUrl = $"data:{contentType};base64,{base64Data}";
        }

        return View(page);
    }

    // 4. Update the entity fields
    product.Name = page.Name;
    product.Brand = page.Brand;
    product.Description = page.Description;
    product.Price = page.Price;
    product.CategoryId = page.CategoryId;
    product.InStock = page.InStock;
    product.Socket = page.Socket;
    product.MemoryType = page.MemoryType;
    product.FormFactor = page.FormFactor;
    product.StorageType = page.StorageType;
    product.Wattage = page.Wattage;
    product.RecommendedPsuWattage = page.RecommendedPsuWattage;
    product.PowerRequirement = page.PowerRequirement;
    // Update the photo ONLY if a new file was uploaded; otherwise keep the old one
    if (newPhotoData != null)
    {
        product.PhotoBytes = newPhotoData.Value.bytes;
        product.PhotoContentType = newPhotoData.Value.contentType;
    }

    // 5. Save changes to PostgreSQL via the repository
    await _koraRepository.UpdateProductAsync(product);

    return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
    }



   // POST: /Admin/Delete/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    if (id <= 0)
    {
        return BadRequest("Invalid product ID.");
    }

    // 1. Load the product, since DeleteProductAsync takes a Product entity
    var product = await _koraRepository.GetProductAsync(id);
    if (product == null)
    {
        return NotFound($"Product with ID {id} not found.");
    }

    // Remember the category ID before deletion to return to the right section
    int categoryId = product.CategoryId;

    // 2. Delete the product via the repository
    bool isDeleted = await _koraRepository.DeleteProductAsync(product);
    if (!isDeleted)
    {
        // In case deletion fails (e.g. DB error or concurrent access)
        TempData["ErrorMessage"] = "Failed to delete the product.";
    }

    // 3. Redirect back to the product list of the same category
    return RedirectToAction(nameof(Index), new { categoryId });
}

    }
}

