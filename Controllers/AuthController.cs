using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using eXpressAPP.Data;
using eXpressAPP.Models;

namespace eXpressAPP.Controllers;

public class AuthController : Controller
{
    private readonly MongoDbContext _context;

    public AuthController(MongoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("UserId") != null)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = await _context.Users
            .Find(u => u.Username == username && u.Password == password)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            ViewBag.Error = "Username atau password salah!";
            return View();
        }

        HttpContext.Session.SetString("UserId", user.Id!);
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("FullName", user.FullName);
        HttpContext.Session.SetInt32("Role", (int)user.Role);

        return RedirectToAction("Index", "Dashboard");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
