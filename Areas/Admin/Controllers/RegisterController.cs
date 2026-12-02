using Microsoft.AspNetCore.Mvc;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RegisterController : Controller
    {
        private readonly DataContext _context;
        public RegisterController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            Functions._Message = string.Empty;
            return View();
        }

        [HttpPost]
        public IActionResult Index(AdminUser auser)
        {
            if (auser == null) return NotFound();

            var check = _context.AdminUsers.Where(u => u.UserName == auser.UserName).FirstOrDefault();
            if (check != null)
            {
                Functions._Message = "Username already exists";
                return RedirectToAction("Index", "Register");
            }

            Functions._Message = string.Empty;
            auser.Password = Functions.MD5Password(auser.Password);
            auser.Role = string.IsNullOrEmpty(auser.Role) ? "Users" : auser.Role;
            auser.IsActive = true;

            _context.AdminUsers.Add(auser);
            _context.SaveChanges();
            return RedirectToAction("Index", "Login");
        }
    }
}