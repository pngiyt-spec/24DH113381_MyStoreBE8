using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using _24DH113381_MyStoreBe1.Models;

namespace _24DH113381_MyStoreBe1.Areas.Admin.Controllers
{
  
    public class AdminUsersController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/AdminUsers
        public ActionResult Index()
        {
            return View(db.Users.ToList());
        }

        // GET: Admin/AdminUsers/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // GET: Admin/AdminUsers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/AdminUsers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Admin/AdminUsers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Username, Password, UserRole, ConfirmPassword")] User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Nếu ModelState không hợp lệ (ví dụ: gõ sai ConfirmPassword),
            // nó sẽ tự động quay lại form và hiển thị lỗi.
            return View(user);
        }

        // GET: Admin/AdminUsers/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Admin/AdminUsers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Username, Password, UserRole, ConfirmPassword")] User user)
        {
            if (ModelState.IsValid)
            {
                // --- THAY THẾ BẰNG KHỐI CODE NÀY ---

                // Kiểm tra xem người dùng có nhập mật khẩu mới hay không
                if (string.IsNullOrEmpty(user.Password))
                {
                    // NẾU ĐỂ TRỐNG: Chỉ cập nhật các trường khác, KHÔNG cập nhật mật khẩu
                    db.Entry(user).State = EntityState.Modified;
                    db.Entry(user).Property(u => u.Password).IsModified = false; // Báo cho EF: "Đừng sửa cột Password"
                }
                else
                {
                    // NẾU CÓ NHẬP: Cập nhật tất cả, bao gồm cả mật khẩu mới
                    db.Entry(user).State = EntityState.Modified;
                }

                db.SaveChanges(); // Lưu thay đổi

                // --- KẾT THÚC KHỐI CODE THAY THẾ ---
            }
            return View(user);
        }

        // GET: Admin/AdminUsers/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Admin/AdminUsers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            // --- BẮT ĐẦU SỬA LỖI ---

            // 1. Tìm và xóa bản ghi Customer liên quan TRƯỚC
            var customer = db.Customers.SingleOrDefault(c => c.Username == id);
            if (customer != null)
            {
                db.Customers.Remove(customer);
            }

            // 2. Tìm và xóa bản ghi User
            User user = db.Users.Find(id);
            db.Users.Remove(user);

            // 3. Lưu tất cả thay đổi
            db.SaveChanges();

            // --- KẾT THÚC SỬA LỖI ---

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
