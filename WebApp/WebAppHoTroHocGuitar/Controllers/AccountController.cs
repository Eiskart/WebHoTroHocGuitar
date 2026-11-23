namespace WebAppHoTroHocGuitar.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppHoTroHocGuitar.Data;
using WebAppHoTroHocGuitar.Models;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string Username, string MatKhau, string returnUrl = null)
    {
        var Id = _context.NguoiDung_DangNhap(Username, MatKhau);
        if (Id == 0)
        {
            ModelState.AddModelError(string.Empty, "Sai tên đăng nhập hoặc mật khẩu.");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // đọc thông tin chi tiết nhân viên và Lưu vào session
        var nd = _context.NguoiDung_CT(Id);
        HttpContext.Session.SetInt32("UserId", Id);
        HttpContext.Session.SetString("Username", nd.Username);
        HttpContext.Session.SetString("DisplayName", nd.Username);

        // Redirect về returnUrl nếu an toàn
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Remove("Username");
        HttpContext.Session.Remove("DisplayName");
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(string Username, string MatKhau)
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(MatKhau))
        {
            ModelState.AddModelError(string.Empty, "Please enter both username and password.");
            return View();
        }

        var cleanUsername = Username.Trim();

        bool exists = _context.NguoiDungs
        .FromSqlRaw("SELECT * FROM NguoiDung")
        .AsEnumerable()
        .Any(u => string.Equals(u.Username, cleanUsername, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập đã tồn tại.");
            return View();
        }

        _context.NguoiDung_Them(cleanUsername, MatKhau);
        return RedirectToAction("Login");
    }
    public IActionResult Details()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToAction("Login");
        }

        var user = _context.NguoiDung_CT(userId.Value);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }
}
