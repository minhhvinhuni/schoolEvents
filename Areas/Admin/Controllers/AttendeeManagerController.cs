using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AttendeeManagerController : Controller
    {
        private readonly DataContext _context;

        public AttendeeManagerController(DataContext context)
        {
            _context = context;
        }

        // Chưa đăng nhập -> trang đăng nhập; không phải admin -> trang chủ
        private IActionResult? CheckAdminAccess()
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            if (!Functions.IsAdmin())
                return RedirectToAction("Index", "Home", new { area = "" });
            return null;
        }

        // Danh sách tham dự, lọc theo sự kiện / trạng thái / từ khóa
        public IActionResult Index(long? postId, string? status, string? keyword)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var query = from r in _context.EventRegistrations
                        join p in _context.viewPostMenus on r.PostID equals p.PostID into pj
                        from p in pj.DefaultIfEmpty()
                        select new AttendeeRow
                        {
                            RegistrationID = r.RegistrationID,
                            PostID = r.PostID,
                            EventTitle = p.Title,
                            StudentCode = r.StudentCode,
                            FullName = r.FullName,
                            Email = r.Email,
                            Phone = r.Phone,
                            RegisteredAt = r.RegisteredAt,
                            Status = r.Status,
                        };

            if (postId != null) query = query.Where(x => x.PostID == postId);

            var baseList = query.ToList();   // dùng để đếm thống kê theo sự kiện đang lọc

            var rows = baseList.AsEnumerable();
            if (!string.IsNullOrEmpty(status))
                rows = rows.Where(x => x.Status == status);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                rows = rows.Where(x =>
                    x.FullName.ToLower().Contains(k) ||
                    (x.StudentCode ?? "").ToLower().Contains(k) ||
                    (x.Email ?? "").ToLower().Contains(k));
            }

            var vm = new AttendeeIndexViewModel
            {
                Rows = rows.OrderByDescending(x => x.RegisteredAt).ToList(),
                PostId = postId,
                Status = status,
                Keyword = keyword,
                CountRegistered = baseList.Count(x => x.Status == EventRegistration.StatusRegistered),
                CountCancelled = baseList.Count(x => x.Status == EventRegistration.StatusCancelled),
                Events = _context.viewPostMenus
                    .Where(p => p.IsActive == true)
                    .OrderByDescending(p => p.PostID)
                    .Select(p => new SelectListItem { Text = p.Title, Value = p.PostID.ToString() })
                    .ToList()
            };
            return View(vm);
        }

        // Xóa hẳn một dòng đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, long? postId, string? status, string? keyword)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var reg = _context.EventRegistrations.Find(id);
            if (reg == null) return NotFound();

            _context.EventRegistrations.Remove(reg);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index), new { postId, status, keyword });
        }
    }
}