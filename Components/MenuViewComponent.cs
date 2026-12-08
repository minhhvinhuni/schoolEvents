using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using schoolEvents.Models;

namespace schoolEvents.Components
{
    [ViewComponent(Name = "MenuView")]
    public class MenuViewComponent : ViewComponent
    {
        private readonly DataContext _context;
        public MenuViewComponent(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfMenu = (from m in _context.Menus
                              where (m.IsActive == true) && (m.Position == 1)
                              select m).ToList();

            // Đếm thông báo mới (ID lớn hơn mốc đã xem lưu trong cookie)
            long lastSeen = 0;
            long.TryParse(Request.Cookies["LastSeenNotiID"], out lastSeen);
            ViewData["NewNotiCount"] = _context.tblNotifications
                .Count(n => n.IsActive == true && n.NotificationID > lastSeen);

            return await Task.FromResult((IViewComponentResult)View("Default", listOfMenu));
        }
    }
}
