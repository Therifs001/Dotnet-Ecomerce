using ecommercw.Models;
using System.Collections.Generic;
using System.Linq;

namespace ecommercw.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    // public ProductService()
    // {
    //     // seed sample products
    //     Add(new Product { Name = "Classic Shirt", Description = "Comfortable cotton shirt", Price = 29.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Shirt", Category = "Apparel" });
    //     Add(new Product { Name = "Sneakers", Description = "Stylish running shoes", Price = 79.50m, ImageUrl = "https://via.placeholder.com/300x200?text=Sneakers", Category = "Footwear" });
    //     Add(new Product { Name = "Leather Wallet", Description = "Genuine leather wallet", Price = 45.00m, ImageUrl = "https://via.placeholder.com/300x200?text=Wallet", Category = "Accessories" });
    //     Add(new Product { Name = "Coffee Mug", Description = "Ceramic mug 350ml", Price = 12.00m, ImageUrl = "https://via.placeholder.com/300x200?text=Mug", Category = "Home" });
    // }

    public IEnumerable<Product> GetAll()
    {
        lock (_lock)
        {
            return _products.ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }

    public void Add(Product product)
    {
        lock (_lock)
        {
            product.Id = _nextId++;
            _products.Add(product);
        }
    }
}
