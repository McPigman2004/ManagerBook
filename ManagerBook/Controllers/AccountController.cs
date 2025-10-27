using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ManagerBook.Models;
using System.Web.Security; // Đảm bảo thư viện này đã có

namespace ManagerBook.Controllers
{
    public class AccountController : Controller
    {
        private managerbookEntities db = new managerbookEntities();

        // =======================================================
        // FIX 1: Thêm [AllowAnonymous]
        // (Để trang Login không tự kiểm tra đăng nhập chính nó)
        // =======================================================
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Username"] != null)
            {
                // Chuyển hướng về trang Sách nếu đã đăng nhập
                return RedirectToAction("Index", "Sach");
            }
            return View(new Account());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Account model, string ReturnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = db.Accounts.FirstOrDefault(
                    a => a.Username.Equals(model.Username) &&
                         a.Password.Equals(model.Password)
                );

                if (user != null)
                {
                    // ĐĂNG NHẬP THÀNH CÔNG!
                    // 1. Lưu Session (bạn đã làm)
                    Session["Username"] = user.Username;
                    Session["Role"] = user.Role;

                    // =======================================================
                    // FIX 2: THÊM DÒNG NÀY ĐỂ TẠO "VÉ" (COOKIE)
                    // (false = không "Remember Me")
                    // =======================================================
                    FormsAuthentication.SetAuthCookie(user.Username, false);

                    // 2. Kiểm tra ReturnUrl (bạn đã làm)
                    if (Url.IsLocalUrl(ReturnUrl))
                    {
                        return Redirect(ReturnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Sach");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        // Action Đăng xuất
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut(); // Xóa "vé"
            return RedirectToAction("Login", "Account");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}