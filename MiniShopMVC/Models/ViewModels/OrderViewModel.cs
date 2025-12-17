
namespace MiniShopMVC.Models;

public class OrderCreateViewModel
{
    public string CustomerName { get; set; } = null!;
    public string CustomerPhone { get; set; } = null!;
    public List<long> SelectedProductIds { get; set; } = new();
}
