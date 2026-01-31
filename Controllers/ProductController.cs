using LayoutASP.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LayoutASP.Controllers;

public class ProductController : Controller
{
    public static bool IsAdmin = false;

    static List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 999.99m, Description = "A high-performance laptop." },
        new Product { Id = 2, Name = "Smartphone", Price = 499.99m, Description = "A latest model smartphone." },
        new Product { Id = 3, Name = "Headphones", Price = 199.99m, Description = "Noise-cancelling headphones." }
    };

    [HttpGet]
    public IActionResult GetAllProducts()
    {
        return View(products);
    }

    [HttpGet]
    public IActionResult AddProduct()
    {
        if (!IsAdmin)
        {
            return RedirectToAction("Login", "Admin");
        }
        return View();
    }

    [HttpPost]
    public IActionResult AddProduct(Product product)
    {
        if (!IsAdmin) return RedirectToAction("Login", "Admin");

        products.Add(product);
        return RedirectToAction("GetAllProducts");
    }

    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        if (!IsAdmin) return RedirectToAction("Login", "Admin");

        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            products.Remove(product);
        }
        return RedirectToAction("GetAllProducts");
    }

    [HttpGet]
    public IActionResult DeleteProduct()
    {
        if (!IsAdmin) return RedirectToAction("Login", "Admin");
        return View();
    }
}