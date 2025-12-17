using Microsoft.EntityFrameworkCore;
using MiniShopMVC.Data;
using MiniShopMVC.Models;
using MiniShopMVC.Models.Entities;

namespace MiniShopMVC.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.ProductOrders)
            .ThenInclude(po => po.Product)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(long id)
    {
        return await _context.Orders
            .Include(o => o.ProductOrders)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task CreateOrderAsync(OrderCreateViewModel model)
    {
        var order = new Order
        {
            OrderDate = DateTime.Now,
            CustomerName = model.CustomerName,
            CustomerPhone = model.CustomerPhone,
            ProductOrders = model.SelectedProductIds
                .Select(id => new ProductOrder
                {
                    ProductId = id
                }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateOrderAsync(long id, OrderCreateViewModel model)
    {
        var order = await _context.Orders
            .Include(o => o.ProductOrders)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return;

        order.CustomerName = model.CustomerName;
        order.CustomerPhone = model.CustomerPhone;

        // УДАЛЯЕМ старые продукты
        _context.ProductOrders.RemoveRange(order.ProductOrders);

        // ДОБАВЛЯЕМ новые
        order.ProductOrders = model.SelectedProductIds
            .Select(pid => new ProductOrder
            {
                ProductId = pid,
                OrderId = id
            }).ToList();

        await _context.SaveChangesAsync();
    }
}
