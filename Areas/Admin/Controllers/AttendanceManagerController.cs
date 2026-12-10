using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AttendanceManagerController : Controller
    {
        private readonly DataContext _context;

        public AttendanceManagerController(DataContext context)
        {
            _context = context;
        }

        private IActionResult? CheckAdminAccess()
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            if (!Functions.IsAdmin())
                return RedirectToAction("Index", "Home", new { area = "" });
            return null;
        }

        // Danh sách người đã điểm danh
        public IActionResult Index(long? postId, string? keyword)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var query = from r in _context.EventRegistrations
                        where r.Status == EventRegistration.StatusAttended
                        join p in _context.viewPostMenus on r.PostID equals p.PostID into pj
                        from p in pj.DefaultIfEmpty()
                        select new AttendanceRow
                        {
                            RegistrationID = r.RegistrationID,
                            PostID = r.PostID,
                            EventTitle = p.Title,
                            StudentCode = r.StudentCode,
                            FullName = r.FullName,
                            Email = r.Email,
                            Phone = r.Phone,
                            CheckInDate = r.CheckInDate
                        };

            if (postId != null) query = query.Where(x => x.PostID == postId);

            var all = query.ToList();
            int attended = all.Count;
            int notYet = _context.EventRegistrations.Count(r =>
                r.Status == EventRegistration.StatusRegistered &&
                (postId == null || r.PostID == postId));

            var rows = all.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                rows = rows.Where(x =>
                    x.FullName.ToLower().Contains(k) ||
                    (x.StudentCode ?? "").ToLower().Contains(k) ||
                    (x.Email ?? "").ToLower().Contains(k));
            }

            int total = attended + notYet;
            var vm = new AttendanceIndexViewModel
            {
                Rows = rows.OrderByDescending(x => x.CheckInDate).ToList(),
                PostId = postId,
                Keyword = keyword,
                CountAttended = attended,
                CountNotYet = notYet,
                Rate = total == 0 ? 0 : (int)Math.Round(attended * 100.0 / total),
                Events = _context.viewPostMenus
                    .Where(p => p.IsActive == true)
                    .OrderByDescending(p => p.PostID)
                    .Select(p => new SelectListItem { Text = p.Title, Value = p.PostID.ToString() })
                    .ToList()
            };
            return View(vm);
        }

        // Hủy điểm danh (bấm nhầm): đưa người đó về lại danh sách tham dự
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UndoCheckIn(int id, long? postId, string? keyword)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var reg = _context.EventRegistrations.Find(id);
            if (reg == null) return NotFound();

            if (reg.Status == EventRegistration.StatusAttended)
            {
                reg.Status = EventRegistration.StatusRegistered;
                reg.CheckInDate = null;
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index), new { postId, keyword });
        }
    }
}