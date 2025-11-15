using _24DH113381_MyStoreBe1.Models;
using _24DH113381_MyStoreBe1.Models.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace _24DH113381_MyStoreBe1.Areas.Admin.Controllers
{
    public class CustomersController : Controller
         {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/Customers
        public ActionResult Index(string searchTerm, string sortOrder, int? page)
        {
            // 1. Khởi tạo ViewModel
            var model = new CustomerSearchVM();

            // 2. Lấy danh sách Customer ban đầu
            var customers = db.Customers.AsQueryable();

           // 3. Xử lý Tìm kiếm [cite: 1328]
            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Tìm theo Tên hoặc Email
                customers = customers.Where(c => c.CustomerName.Contains(searchTerm) ||
                                               c.CustomerEmail.Contains(searchTerm));
            }

            // 4. Xử lý Sắp xếp [cite: 1341]
                        // Mặc định sắp xếp theo tên A-Z
            switch (sortOrder)
            {
                case "name_desc":
                    customers = customers.OrderByDescending(c => c.CustomerName);
                    break;
                case "email_asc":
                    customers = customers.OrderBy(c => c.CustomerEmail);
                    break;
                case "email_desc":
                    customers = customers.OrderByDescending(c => c.CustomerEmail);
                    break;
                default: // "name_asc" hoặc rỗng
                    customers = customers.OrderBy(c => c.CustomerName);
                    break;
            }

          // 5. Xử lý Phân trang [cite: 1368]
            int pageNumber = (page ?? 1);
            int pageSize = 10; // 10 khách hàng mỗi trang

            // 6. Gán kết quả vào ViewModel
            model.Customers = customers.ToPagedList(pageNumber, pageSize);

            // Giữ lại các giá trị tìm kiếm/sắp xếp để hiển thị trên View
            model.SearchTerm = searchTerm;
            model.SortOrder = sortOrder;

            return View(model);
        }
        // GET: Admin/Customers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }

            // NÂNG CẤP: Lấy danh sách đơn hàng của khách hàng này
            // (Giả sử Model Customer có Navigation Property tên là 'Orders')
            var orders = db.Orders.Where(o => o.CustomerID == id.Value).ToList();
            ViewBag.Orders = orders; // Gửi danh sách đơn hàng sang View

            return View(customer);
        }

        // GET: Admin/Customers/Create
        public ActionResult Create()
        {
            ViewBag.Username = new SelectList(db.Users, "Username", "Password");
            return View();
        }

        // POST: Admin/Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CustomerID,CustomerName,CustomerPhone,CustomerEmail,CustomerAddress,Username")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Customers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Username = new SelectList(db.Users, "Username", "Password", customer.Username);
            return View(customer);
        }

        // GET: Admin/Customers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            ViewBag.Username = new SelectList(db.Users, "Username", "Password", customer.Username);
            return View(customer);
        }
        // POST: Admin/Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CustomerID,CustomerName,CustomerPhone,CustomerEmail,CustomerAddress,Username")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Username = new SelectList(db.Users, "Username", "Password", customer.Username);
            return View(customer);
        }

        // GET: Admin/Customers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Admin/Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }

            // --- BẮT ĐẦU SỬA Ở ĐÂY ---

            // 1. Tìm tất cả đơn hàng (Orders) của khách hàng này
          
            var relatedOrders = db.Orders.Where(o => o.CustomerID == id).ToList();

            // 2. XÓA tất cả các đơn hàng đó
            if (relatedOrders.Any())
            {
                db.Orders.RemoveRange(relatedOrders); // Xóa hết
            }

            // 3. Bây giờ mới xóa khách hàng
            db.Customers.Remove(customer);

            // 4. Lưu tất cả thay đổi (xóa đơn hàng VÀ xóa khách hàng)
            //    trong cùng 1 giao dịch.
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