using Microsoft.AspNetCore.Mvc;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Controllers;

public class AttendanceController : Controller
{
    private readonly DataContext _context;

    public AttendanceController(DataContext context)
    {
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CheckIn(long postId)
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login", new { area = "Admin" });

        var post = _context.viewPostMenus.FirstOrDefault(p => p.PostID == postId && p.IsActive == true);
        if (post == null) return NotFound();

        // Chỉ tìm đăng ký của chính người dùng này, cho đúng sự kiện này
        var reg = _context.EventRegistrations
            .FirstOrDefault(r => r.PostID == postId && r.UserID == Functions._UserID);

        if (reg == null || reg.Status == EventRegistration.StatusCancelled)
        {
            TempData["AttMessage"] = "Bạn chưa đăng ký sự kiện này nên không thể điểm danh.";
            TempData["AttOk"] = false;
        }
        else if (reg.Status == EventRegistration.StatusAttended)
        {
            TempData["AttMessage"] = "Bạn đã điểm danh sự kiện này rồi.";
            TempData["AttOk"] = false;
        }
        else
        {
            reg.Status = EventRegistration.StatusAttended;
            reg.CheckInDate = DateTime.Now;
            _context.SaveChanges();
            TempData["AttMessage"] = "Điểm danh thành công!";
            TempData["AttOk"] = true;
        }

        return Redirect("/" + Functions.TitleSlugGeneration("post", post.Title, post.PostID));
    }
}