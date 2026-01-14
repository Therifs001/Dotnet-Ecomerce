using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using ecommercw.Models;

namespace ecommercw.Services;

public class CartService : ICartService
{
    private const string SessionKey = "cart";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public void Add(int productId)
    {
        var items = Session.GetJson<List<CartItem>>(SessionKey) ?? new List<CartItem>();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            items.Add(new CartItem { ProductId = productId, Quantity = 1 });
        }
        else
        {
            item.Quantity++;
        }

        Session.SetJson(SessionKey, items);
    }

    public IEnumerable<CartItem> GetAll()
    {
        return Session.GetJson<List<CartItem>>(SessionKey) ?? Enumerable.Empty<CartItem>();
    }

    public void Remove(int productId)
    {
        var items = Session.GetJson<List<CartItem>>(SessionKey) ?? new List<CartItem>();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            items.Remove(item);
            Session.SetJson(SessionKey, items);
        }
    }

    public void Clear()
    {
        Session.Remove(SessionKey);
    }
}
