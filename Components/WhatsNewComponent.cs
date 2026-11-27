using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using schoolEvents.Models;

namespace schoolEvents.Components
{
    [ViewComponent(Name = "WhatsNew")]
    public class WhatsNewComponent : ViewComponent
    {
        private readonly DataContext _context;
        public WhatsNewComponent(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfPost = (from p in _context.viewPostMenus
                              where (p.IsActive == true)
                              orderby p.PostID descending
                              select p).Skip(3).Take(8).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", listOfPost));
        }
    }
}