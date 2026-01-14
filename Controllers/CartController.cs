using ecommercw.Data;
using ecommercw.Helpers;
using ecommercw.Models;
using Microsoft.AspNetCore.Mvc;

namespace ecommercw.Controllers;

public class CartController : Controller
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
        return View(cart);
    }

    public IActionResult Add(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
        var item = cart.FirstOrDefault(c => c.ProductId == id);

        if (item != null)
        {
            item.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                NamaProduk = product.NamaProduk,
                Harga = product.Harga,
                Quantity = 1
            });
        }

        HttpContext.Session.SetObject("cart", cart);

        // 🔥 NOTIF
        TempData["success"] = $"Berhasil menambahkan {product.NamaProduk} ke Cart";

        // ⛔ JANGAN redirect ke Cart
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Plus(int id)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("cart");
        cart.First(c => c.ProductId == id).Quantity++;
        HttpContext.Session.SetObject("cart", cart);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Minus(int id)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("cart");
        var item = cart.First(c => c.ProductId == id);

        item.Quantity--;
        if (item.Quantity <= 0)
            cart.Remove(item);

        HttpContext.Session.SetObject("cart", cart);
        return RedirectToAction(nameof(Index));
    }
}