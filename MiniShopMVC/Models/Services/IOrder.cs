using MiniShopMVC.Models;
using MiniShopMVC.Models.Entities;

namespace MiniShopMVC.Services;

public interface IOrderService
{
    Task<List<Order>> GetOrdersAsync();
    Task<Order?> GetOrderByIdAsync(long id);
    Task CreateOrderAsync(OrderCreateViewModel model);
    Task UpdateOrderAsync(long id, OrderCreateViewModel model);
}