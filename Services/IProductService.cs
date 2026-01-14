using ecommercw.Models;
using System.Collections.Generic;

namespace ecommercw.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    void Add(Product product);
}
