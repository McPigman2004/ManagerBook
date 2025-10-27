using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ManagerBook.Models;
using System.Net; // <-- THÊM THƯ VIỆN NÀY (Rất quan trọng)

namespace ManagerBook.Controllers
{
    [Authorize]
    public class SachController : Controller
    {
        private managerbookEntities db = new managerbookEntities();

        [HttpGet]
        public ActionResult Index()
        {
            var tatCaSach = db.Books.Include(b => b.Category);
            return View(tatCaSach.ToList());
        }

        [HttpGet]
        public ActionResult themsach()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult themsach([Bind(Include = "Title,Author,Description,Price,CategoryId")] Book book)
        {
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index", "Sach");
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // 1. Tìm Sách theo Id
            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }
            // 2. Tải Dropdown Category (và chọn sẵn CategoryId hiện tại)
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            // 3. Gửi Sách sang View
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Author,Description,Price,CategoryId")] Book book)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = db.Books.Include(b => b.Category).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            db.Books.Remove(book);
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