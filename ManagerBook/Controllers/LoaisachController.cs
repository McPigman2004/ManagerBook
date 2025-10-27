using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ManagerBook.Models;
using System.Net;

namespace ManagerBook.Controllers
{
    [Authorize]
    public class LoaisachController : Controller
    {

        private managerbookEntities db = new managerbookEntities();

        public ActionResult Index()
        {
            var danhSachLoaiSach = db.Categories.ToList();
            return View(danhSachLoaiSach);
        }

        [HttpGet]
        public ActionResult Themloai()
        {
            return View(new ManagerBook.Models.Category());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Themloai([Bind(Include = "Name")] Category category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Categories.Add(category);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: Không thể thêm loại sách. Tên có thể đã tồn tại.");
            }
            return View(category);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // 1. Tìm loại sách theo Id
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            // 2. Gửi loại sách tìm được sang View
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                // 3. Cập nhật trạng thái của đối tượng là "Đã sửa"
                db.Entry(category).State = EntityState.Modified;
                // 4. Lưu thay đổi
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            // Nếu lỗi, trả về View với dữ liệu đã nhập
            return View(category);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // 1. Tìm loại sách
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            // 2. Gửi sang View để xác nhận
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // 3. Tìm loại sách
            Category category = db.Categories.Find(id);
            // 4. Xóa
            db.Categories.Remove(category);
            // 5. Lưu CSDL
            db.SaveChanges();
            return RedirectToAction("Index");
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