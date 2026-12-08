using Microsoft.AspNetCore.Mvc;
using schoolEvents.Models;

namespace schoolEvents.Controllers;

public class NotificationController : Controller
{
    public const string SeenCookie = "LastSeenNotiID";
    private readonly DataContext _context;

    public NotificationController(DataContext context)
    {
        _context = context;
    }

    // Danh sách thông báo (chỉ thông báo đang bật)
    public IActionResult Index()
    {
        var items = _context.tblNotifications
            .Where(n => n.IsActive == true)
            .OrderByDescending(n => n.CreatedDate)
            .ThenByDescending(n => n.NotificationID)
            .ToList();

        // Đã mở danh sách => đánh dấu đã xem tới ID lớn nhất, badge về 0
        long lastSeen = 0;
        long.TryParse(Request.Cookies[SeenCookie], out lastSeen);
        ViewBag.LastSeen = lastSeen;   // để view tô đậm thông báo mới

        if (items.Count > 0)
        {
            Response.Cookies.Append(SeenCookie, items.Max(n => n.NotificationID).ToString(),
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1), IsEssential = true });
        }
        return View(items);
    }

    // Xem chi tiết 1 thông báo
    public IActionResult Details(long? id)
    {
        if (id == null) return NotFound();

        var noti = _context.tblNotifications
            .FirstOrDefault(n => n.NotificationID == id && n.IsActive == true);
        if (noti == null) return NotFound();

        // Bài viết/sự kiện liên quan (nếu có)
        if (noti.PostID != null)
        {
            ViewBag.Post = _context.viewPostMenus
                .FirstOrDefault(p => p.PostID == noti.PostID && p.IsActive == true);
        }

        // Cập nhật mốc đã xem nếu thông báo này mới hơn mốc hiện tại
        long lastSeen = 0;
        long.TryParse(Request.Cookies[SeenCookie], out lastSeen);
        if (noti.NotificationID > lastSeen)
        {
            Response.Cookies.Append(SeenCookie, noti.NotificationID.ToString(),
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1), IsEssential = true });
        }
        return View(noti);
    }
}
