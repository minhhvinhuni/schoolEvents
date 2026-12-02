using Microsoft.AspNetCore.Mvc;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginManagerController : Controller
    {
        private readonly DataContext _context;

        public LoginManagerController(DataContext context)
        {
            _context = context;
        }

        // Chặn người chưa đăng nhập hoặc không phải Admin
        private IActionResult? CheckAdminAccess()
        {
            if (!Functions.IsLogin())
            {
                Functions._Message = "Vui lòng đăng nhập để tiếp tục.";
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            }

            if (Functions._Role != "Admin")
            {
                Functions._Message = "Bạn không có quyền truy cập chức năng quản lý phân quyền.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            return null;
        }

        // 1. Hiển thị danh sách tài khoản & phân quyền
        [HttpGet]
        public IActionResult Index()
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var users = _context.AdminUsers
                .OrderBy(u => u.UserID)
                .ToList();

            return View(users);
        }

        // 2. Cập nhật vai trò ("Admin" / "Users")
        [HttpPost]
        public IActionResult UpdateRole(int userId, string role)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            if (userId == Functions._UserID)
            {
                Functions._Message = "Không thể tự thay đổi quyền của tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var user = _context.AdminUsers.FirstOrDefault(u => u.UserID == userId);
            if (user == null)
            {
                Functions._Message = "Không tìm thấy tài khoản cần cập nhật.";
                return RedirectToAction(nameof(Index));
            }

            string normalizedRole = role == "Admin" ? "Admin" : "Users";
            user.Role = normalizedRole;

            _context.AdminUsers.Update(user);
            _context.SaveChanges();

            Functions._Message = $"Đã cập nhật quyền của tài khoản \"{user.UserName}\" thành {normalizedRole}.";
            return RedirectToAction(nameof(Index));
        }

        // 3. Khóa / mở khóa tài khoản (IsActive)
        [HttpPost]
        public IActionResult ToggleActive(int userId)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            var user = _context.AdminUsers.FirstOrDefault(u => u.UserID == userId);
            if (user == null)
            {
                Functions._Message = "Không tìm thấy tài khoản cần thay đổi trạng thái.";
                return RedirectToAction(nameof(Index));
            }

            if (userId == Functions._UserID && user.IsActive == true)
            {
                Functions._Message = "Không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            bool currentActive = user.IsActive == true;
            user.IsActive = !currentActive;

            _context.AdminUsers.Update(user);
            _context.SaveChanges();

            Functions._Message = user.IsActive == true
                ? $"Đã mở khóa tài khoản \"{user.UserName}\"."
                : $"Đã khóa tài khoản \"{user.UserName}\".";

            return RedirectToAction(nameof(Index));
        }

        // 4. Đặt lại mật khẩu (mã hóa MD5 giống lúc đăng ký/đăng nhập)
        [HttpPost]
        public IActionResult ResetPassword(int userId, string newPassword)
        {
            var denied = CheckAdminAccess();
            if (denied != null) return denied;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                Functions._Message = "Mật khẩu mới không được để trống.";
                return RedirectToAction(nameof(Index));
            }

            var user = _context.AdminUsers.FirstOrDefault(u => u.UserID == userId);
            if (user == null)
            {
                Functions._Message = "Không tìm thấy tài khoản cần đặt lại mật khẩu.";
                return RedirectToAction(nameof(Index));
            }

            user.Password = Functions.MD5Password(newPassword);

            _context.AdminUsers.Update(user);
            _context.SaveChanges();

            Functions._Message = $"Đã đặt lại mật khẩu cho tài khoản \"{user.UserName}\".";
            return RedirectToAction(nameof(Index));
        }
    }
}