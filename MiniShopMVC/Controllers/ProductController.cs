using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniShopMVC.Models;
using MiniShopMVC.Models.Filters;
using MiniShopMVC.Services;

namespace MiniShopMVC.Controllers;

public class ProductController(
    IProductService service,
    ICategoryService categoryService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await service.GetProductsAsync();
        return View(products);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await categoryService.GetCategoriesAsync(new CategoryFilter());

        ViewBag.Categories = categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToList();

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(ProductAddViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await categoryService.GetCategoriesAsync(new CategoryFilter());

            ViewBag.Categories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View(model);
        }

        await service.AddProductAsync(model);
        TempData["Success"] = "Продукт создан";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Update(long id)
    {
        var product = await service.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        var categories = await categoryService.GetCategoriesAsync(new CategoryFilter());

        ViewBag.Categories = categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == product.CategoryId
            })
            .ToList();

        var model = new ProductAddViewModel
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> Update(long id, ProductAddViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await categoryService.GetCategoriesAsync(new CategoryFilter());

            ViewBag.Categories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = c.Id == model.CategoryId
                })
                .ToList();

            return View(model);
        }

        await service.UpdateProductAsync(id, model);
        TempData["Success"] = "Продукт обновлён";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(long id)
    {
        await service.DeleteProductAsync(id);
        TempData["Success"] = "Продукт удалён";
        return RedirectToAction(nameof(Index));
    }
}
