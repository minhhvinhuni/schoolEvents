using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using schoolEvents.Areas.Admin.Models;
using schoolEvents.Models;
using schoolEvents.Utilities;

namespace schoolEvents.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NotificationManagerController : Controller
    {
        private readonly DataContext _context;

        public NotificationManagerController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login");

            var items = _context.tblNotifications
                .OrderByDescending(n => n.NotificationID)
                .ToList();
            return View(items);
        }

        public IActionResult Create()
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login");

            var postList = (from p in _context.viewPostMenus
                            select new SelectListItem()
                            {
                                Text = p.Title,
                                Value = p.PostID.ToString()
                            }).ToList();

            postList.Insert(0, new SelectListItem()
            {
                Text = "--- Thông báo chung ---",
                Value = ""
            });

            ViewBag.postList = postList;
            return View();
        }

        [HttpPost]
        public IActionResult Create(tblNotification noti)
        {
            if (ModelState.IsValid)
            {
                noti.CreatedDate = DateTime.Now;
                noti.IsActive = noti.IsActive ?? true;

                _context.tblNotifications.Add(noti);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(noti);
        }

        public IActionResult Edit(long? id)
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login");

            if (id == null || id == 0)
            {
                return NotFound();
            }

            var noti = _context.tblNotifications.Find(id);
            if (noti == null)
            {
                return NotFound();
            }

            var postList = (from p in _context.viewPostMenus
                            select new SelectListItem()
                            {
                                Text = p.Title,
                                Value = p.PostID.ToString()
                            }).ToList();

            postList.Insert(0, new SelectListItem()
            {
                Text = "--- Thông báo chung ---",
                Value = ""
            });

            ViewBag.postList = postList;
            return View(noti);
        }

        [HttpPost]
        public IActionResult Edit(viewPostMenu post, string? updateNote) // Đổi tblPost sang Model sự kiện/bài viết của bạn
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login");

            if (ModelState.IsValid)
            {
                var existingPost = _context.viewPostMenus.FirstOrDefault(p => p.PostID == post.PostID); // Đổi DbSet/khóa chính cho khớp
                if (existingPost == null)
                {
                    return NotFound();
                }

                // Cập nhật các trường của sự kiện / bài viết
                existingPost.Title = post.Title;
                existingPost.Abstract = post.Abstract;
                existingPost.Contents = post.Contents;
                existingPost.Images = post.Images;
                existingPost.IsActive = post.IsActive;
                existingPost.PostID = post.PostID;

                // Nếu có nhập ghi chú thì sinh thêm 1 dòng thông báo mới
                if (!string.IsNullOrWhiteSpace(updateNote))
                {
                    var noti = new tblNotification
                    {
                        Title = $"Cập nhật sự kiện: {existingPost.Title}",
                        Contents = updateNote.Trim(),
                        PostID = existingPost.PostID,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _context.tblNotifications.Add(noti);
                }

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(post);
        }

        public IActionResult Delete(long? id)
        {
            if (!Functions.IsLogin())
                return RedirectToAction("Index", "Login");

            if (id == null || id == 0)
            {
                return NotFound();
            }

            var noti = _context.tblNotifications.Find(id);
            if (noti == null)
            {
                return NotFound();
            }

            return View(noti);
        }

        [HttpPost]
        public IActionResult Delete(long id)
        {
            var delNoti = _context.tblNotifications.Find(id);
            if (delNoti == null)
            {
                return NotFound();
            }

            _context.tblNotifications.Remove(delNoti);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}