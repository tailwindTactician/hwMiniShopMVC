using Microsoft.AspNetCore.Mvc;
using MiniShopMVC.Models;
using MiniShopMVC.Services;

namespace MiniShopMVC.Controllers;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IProductService _productService;

    public OrderController(
        IOrderService orderService,
        IProductService productService)
    {
        _orderService = orderService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetOrdersAsync();
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _productService.GetProductsAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderCreateViewModel model)
    {
        await _orderService.CreateOrderAsync(model);
        return RedirectToAction(nameof(Index));
    }

    // ===== UPDATE =====

    [HttpGet]
    public async Task<IActionResult> Update(long id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();

        ViewBag.Products = await _productService.GetProductsAsync();
        ViewBag.OrderId = id;

        return View(new OrderCreateViewModel
        {
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            SelectedProductIds = order.ProductOrders
                .Select(po => po.ProductId)
                .ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Update(long id, OrderCreateViewModel model)
    {
        await _orderService.UpdateOrderAsync(id, model);
        return RedirectToAction(nameof(Index));
    }
}