using Microsoft.AspNetCore.Mvc;

namespace LayoutASP.Controllers;

public class AdminController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "admin" && password == "admin")
        {
            ProductController.IsAdmin = true;
            return RedirectToAction("GetAllProducts", "Product");
        }

        return View();
    }

    public IActionResult Logout()
    {
        ProductController.IsAdmin = false;
        return RedirectToAction("GetAllProducts", "Product");
    }
}