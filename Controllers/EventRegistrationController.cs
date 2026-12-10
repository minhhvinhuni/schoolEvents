using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Controllers;

public class EventRegistrationController : Controller
{
    private readonly DataContext _context;

    public EventRegistrationController(DataContext context)
    {
        _context = context;
    }

    private IActionResult BackToPost(viewPostMenu post)
    {
        return Redirect("/" + Functions.TitleSlugGeneration("post", post.Title, post.PostID));
    }

    // Trang nhập thông tin đăng ký
    [HttpGet]
    public IActionResult Register(long postId)
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login", new { area = "Admin" });

        var post = _context.viewPostMenus.FirstOrDefault(p => p.PostID == postId && p.IsActive == true);
        if (post == null) return NotFound();

        var existing = _context.EventRegistrations
            .FirstOrDefault(r => r.PostID == postId && r.UserID == Functions._UserID);

        if (existing != null && existing.Status != EventRegistration.StatusCancelled)
        {
            TempData["RegMessage"] = "Bạn đã đăng ký sự kiện này rồi.";
            return BackToPost(post);
        }

        var user = _context.AdminUsers.FirstOrDefault(u => u.UserID == Functions._UserID);

        ViewBag.Post = post;
        return View(new EventRegistration
        {
            PostID = postId,
            FullName = existing?.FullName ?? user?.UserName ?? "",
            StudentCode = existing?.StudentCode,
            Email = existing?.Email ?? user?.Email,
            Phone = existing?.Phone
        });
    }

    // Lưu đăng ký
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register([Bind("PostID,StudentCode,FullName,Email,Phone")] EventRegistration model)
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login", new { area = "Admin" });

        var post = _context.viewPostMenus.FirstOrDefault(p => p.PostID == model.PostID && p.IsActive == true);
        if (post == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Post = post;
            return View(model);
        }

        int userId = Functions._UserID;
        var reg = _context.EventRegistrations.FirstOrDefault(r => r.PostID == model.PostID && r.UserID == userId);

        if (reg == null)
        {
            _context.EventRegistrations.Add(new EventRegistration
            {
                PostID = model.PostID,
                UserID = userId,
                StudentCode = model.StudentCode?.Trim(),
                FullName = model.FullName.Trim(),
                Email = model.Email?.Trim(),
                Phone = model.Phone?.Trim(),
                RegisteredAt = DateTime.Now,
                Status = EventRegistration.StatusRegistered
            });
        }
        else if (reg.Status == EventRegistration.StatusCancelled)
        {
            // Đăng ký lại sau khi hủy: dùng lại dòng cũ, cập nhật thông tin mới
            reg.StudentCode = model.StudentCode?.Trim();
            reg.FullName = model.FullName.Trim();
            reg.Email = model.Email?.Trim();
            reg.Phone = model.Phone?.Trim();
            reg.RegisteredAt = DateTime.Now;
            reg.Status = EventRegistration.StatusRegistered;
        }
        else
        {
            TempData["RegMessage"] = "Bạn đã đăng ký sự kiện này rồi.";
            return BackToPost(post);
        }

        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            // Bấm đăng ký 2 lần cùng lúc, ràng buộc duy nhất chặn dòng thứ hai
            TempData["RegMessage"] = "Bạn đã đăng ký sự kiện này rồi.";
            return BackToPost(post);
        }

        return RedirectToAction(nameof(Success), new { postId = model.PostID });
    }

    // Trang báo đăng ký thành công
    [HttpGet]
    public IActionResult Success(long postId)
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login", new { area = "Admin" });

        var post = _context.viewPostMenus.FirstOrDefault(p => p.PostID == postId);
        if (post == null) return NotFound();

        var registered = _context.EventRegistrations.Any(r =>
            r.PostID == postId && r.UserID == Functions._UserID &&
            r.Status == EventRegistration.StatusRegistered);
        if (!registered) return BackToPost(post);

        ViewBag.Post = post;
        return View();
    }

    // Hủy đăng ký
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(long postId)
    {
        if (!Functions.IsLogin())
            return RedirectToAction("Index", "Login", new { area = "Admin" });

        var post = _context.viewPostMenus.FirstOrDefault(p => p.PostID == postId);
        if (post == null) return NotFound();

        var reg = _context.EventRegistrations
            .FirstOrDefault(r => r.PostID == postId && r.UserID == Functions._UserID);

        if (reg == null || reg.Status == EventRegistration.StatusCancelled)
        {
            TempData["RegMessage"] = "Bạn chưa đăng ký sự kiện này.";
        }
        else if (reg.Status == EventRegistration.StatusAttended)
        {
            TempData["RegMessage"] = "Bạn đã điểm danh nên không thể hủy đăng ký.";
        }
        else
        {
            reg.Status = EventRegistration.StatusCancelled;
            _context.SaveChanges();
            TempData["RegMessage"] = "Đã hủy đăng ký sự kiện.";
        }
        return BackToPost(post);
    }
}