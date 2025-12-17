using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniShopMVC.Data;
using MiniShopMVC.Models;
using MiniShopMVC.Models.Entities;
using MiniShopMVC.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ProductService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<Product>> GetProductsAsync()
        => await _context.Products.Include(p => p.Category).ToListAsync();

    public async Task<Product> GetProductByIdAsync(long id)
        => await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product> AddProductAsync(ProductAddViewModel model)
    {
        var product = _mapper.Map<Product>(model);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateProductAsync(long id, ProductAddViewModel model)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return null!;

        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.CategoryId = model.CategoryId;

        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> DeleteProductAsync(long id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return null!;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return product;
    }
}