using Microsoft.AspNetCore.Mvc;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly DataContext _context;

        public LoginController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(AdminUser user)
        {
            if (user == null) return NotFound();

            string inputUserName = (user.UserName ?? string.Empty).Trim();
            string pw = Functions.MD5Password(user.Password);

            var check = _context.AdminUsers
                .FirstOrDefault(u => u.UserName != null && u.UserName.Trim() == inputUserName && u.Password == pw);

            if (check == null)
            {
                Functions._Message = "Sai tên đăng nhập hoặc mật khẩu!";
                return RedirectToAction("Index", "Login");
            }

            // SỬA DÒNG NÀY: dùng != true thay vì == false để chặn cả null lẫn false
            if (check.IsActive != true)
            {
                Functions._Message = "Tài khoản đang bị khóa, không thể đăng nhập!";
                return RedirectToAction("Index", "Login");
            }

            Functions._Message = string.Empty;
            Functions._UserID = check.UserID;
            Functions._UserName = string.IsNullOrEmpty(check.UserName) ? string.Empty : check.UserName;
            Functions._Email = string.IsNullOrEmpty(check.Email) ? string.Empty : check.Email;
            Functions._Role = string.IsNullOrEmpty(check.Role) ? "Users" : check.Role.Trim();

            if (Functions._Role == "Admin")
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}