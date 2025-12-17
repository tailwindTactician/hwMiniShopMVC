using Microsoft.AspNetCore.Mvc;
using MiniShopMVC.Models;
using MiniShopMVC.Models.Filters;
using MiniShopMVC.Services;

namespace MiniShopMVC.Controllers;

public class CategoryController(ICategoryService service) : Controller
{ 
    public async Task<IActionResult> Index()
    {
        ViewBag.Title = "Список категорий";
        var categories = await service.GetCategoriesAsync(new CategoryFilter());
        return View(categories);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Title = "Создание категории";
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CategoryAddViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Title = "Создание категории";
            return View(model);
        }

        await service.AddCategoryAsync(model);
        TempData["Success"] = "Категория создана";
        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet]
    public async Task<IActionResult> Update(long id)
    {
        var category = (await service.GetCategoriesAsync(
            new CategoryFilter { Id = id })).FirstOrDefault();

        if (category == null)
            return NotFound();

        ViewBag.Title = "Редактирование категории";
        ViewBag.CategoryId = id;

        return View(new CategoryAddViewModel
        {
            Name = category.Name
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(long id, CategoryAddViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Title = "Редактирование категории";
            ViewBag.CategoryId = id;
            return View(model);
        }

        await service.UpdateCategoryAsync(id, model);
        TempData["Success"] = "Категория обновлена";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(long id)
    {
        await service.DeleteCategoryAsync(id);
        TempData["Success"] = "Категория удалена";
        return RedirectToAction(nameof(Index));
    }
}
