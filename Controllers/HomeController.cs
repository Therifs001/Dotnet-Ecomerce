using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ecommercw.Models;
using ecommercw.Services;
using System.Linq;

namespace ecommercw.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly ICartService _cartService;

    public HomeController(IProductService productService, ICartService cartService)
    {
        _productService = productService;
        _cartService = cartService;
    }

    public IActionResult Index()
    {
        var products = _productService.GetAll();
        return View(products);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _productService.Add(product);
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(int id)
    {
        var product = _productService.GetById(id);
        if (product == null) return NotFound();

        _cartService.Add(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Cart()
    {
        var items = _cartService.GetAll();
        var vm = new CartViewModel();

        foreach (var ci in items)
        {
            var p = _productService.GetById(ci.ProductId);
            if (p == null) continue;

            vm.Items.Add(new CartViewModel.CartItemVm
            {
                Product = p,
                Quantity = ci.Quantity,
                Subtotal = p.Price * ci.Quantity
            });
        }

        vm.Total = vm.Items.Sum(i => i.Subtotal);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int id)
    {
        _cartService.Remove(id);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearCart()
    {
        _cartService.Clear();
        return RedirectToAction(nameof(Cart));
    }
}
