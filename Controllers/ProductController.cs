using ecommercw.Data;
using ecommercw.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ecommercw.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // READ
    public IActionResult Index()
    {
        return View(_context.Products.Include(p => p.Kategori).ToList());
    }

    // CREATE
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);

        _context.Products.Add(product);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // EDIT
    public IActionResult Edit(int id)
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View(_context.Products.Find(id));
    }

    [HttpPost]
    public IActionResult Edit(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var data = _context.Products.Find(id);
        _context.Products.Remove(data);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}