using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly DataContext _context;
    public HomeController(ILogger<HomeController> logger, DataContext context)
    {
        _logger = logger;
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    [Route("/post-{slug}-{id:long}.html", Name = "Details")]
    public IActionResult Details(long? id)
    {
        if (id == null) return NotFound();
        var post = _context.viewPostMenus.FirstOrDefault(m => (m.PostID == id) && (m.IsActive == true));
        if (post == null) return NotFound();
        ViewBag.RegStatus = null;
        if (Functions.IsLogin())
        {
            ViewBag.RegStatus = _context.EventRegistrations
                .Where(r => r.PostID == id && r.UserID == Functions._UserID)
                .Select(r => r.Status)
                .FirstOrDefault();
        }
        return View(post);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
