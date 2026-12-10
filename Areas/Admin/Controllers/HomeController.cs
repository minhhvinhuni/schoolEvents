using Microsoft.AspNetCore.Mvc;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    private readonly DataContext _context;

    public HomeController(DataContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login");
        if (!Functions.IsAdmin())
            return RedirectToAction("Index", "Home", new { area = "" });

        // 1) Gom số liệu theo từng sự kiện
        var groups = _context.EventRegistrations
            .GroupBy(r => r.PostID)
            .Select(g => new
            {
                PostID = g.Key,
                Registered = g.Count(x => x.Status == EventRegistration.StatusRegistered),
                Attended = g.Count(x => x.Status == EventRegistration.StatusAttended),
                Cancelled = g.Count(x => x.Status == EventRegistration.StatusCancelled)
            })
            .ToList();

        var ids = groups.Select(g => g.PostID).ToList();
        var titles = _context.viewPostMenus
            .Where(p => ids.Contains(p.PostID))
            .ToList()
            .GroupBy(p => p.PostID)
            .ToDictionary(g => g.Key, g => g.First().Title ?? $"Sự kiện #{g.Key}");

        var events = groups
            .Select(g => new EventStat
            {
                PostID = g.PostID,
                Title = titles.TryGetValue(g.PostID, out var t) ? t : $"Sự kiện #{g.PostID}",
                Registered = g.Registered,
                Attended = g.Attended,
                Cancelled = g.Cancelled
            })
            .OrderByDescending(e => e.Total)
            .ToList();

        // 2) Số lượt đăng ký theo ngày (14 ngày gần nhất)
        var from = DateTime.Today.AddDays(-13);
        var perDay = _context.EventRegistrations
            .Where(r => r.RegisteredAt >= from)
            .ToList()
            .GroupBy(r => r.RegisteredAt.Date)
            .ToDictionary(g => g.Key, g => g.Count());

        var vm = new DashboardViewModel
        {
            Events = events,
            TotalEvents = _context.viewPostMenus
                .Where(p => p.IsActive == true)
                .Select(p => p.PostID).Distinct().Count(),
            TotalRegistrations = events.Sum(e => e.Total),
            TotalAttended = events.Sum(e => e.Attended),
            TotalCancelled = events.Sum(e => e.Cancelled),
            TotalUsers = _context.AdminUsers.Count(u => u.IsActive == true)
        };
        vm.AttendRate = vm.TotalRegistrations == 0
            ? 0 : (int)Math.Round(vm.TotalAttended * 100.0 / vm.TotalRegistrations);

        for (int i = 0; i < 14; i++)
        {
            var d = from.AddDays(i);
            vm.DailyLabels.Add(d.ToString("dd/MM"));
            vm.DailyCounts.Add(perDay.TryGetValue(d, out var c) ? c : 0);
        }

        return View(vm);
    }

    public IActionResult Logout()
    {
        Functions._UserID = 0;
        Functions._UserName = string.Empty;
        Functions._Email = string.Empty;
        Functions._Role = string.Empty;
        Functions._Message = string.Empty;
        return RedirectToAction("Index", "Home");
    }
}