using ecommercw.Models;
using System.Collections.Generic;

namespace ecommercw.Services;

public interface ICartService
{
    void Add(int productId);
    IEnumerable<CartItem> GetAll();
    void Remove(int productId);
    void Clear();
}
