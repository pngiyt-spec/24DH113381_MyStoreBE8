using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using _24DH113381_MyStoreBe1.Models;
using _24DH113381_MyStoreBe1.Models.ViewModel;
using PagedList;
namespace _24DH113381_MyStoreBe1.Areas.Admin.Controllers
{
 
    public class ProductsController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();


        // GET: Admin/Products
        public ActionResult Index(string searchTerm, decimal? minPrice, decimal? maxPrice, string sortOrder, int? page)
        {
            // 1. Khởi tạo ViewModel
            var model = new ProductSearchVM();

            // 2. Lấy danh sách sản phẩm
            var products = db.Products.Include(p => p.Category).AsQueryable();

            // 3. Lọc theo searchTerm (nếu có)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDescription.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm)
                );
            }

            // 4. Lọc theo giá
            if (minPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice <= maxPrice.Value);
            }

            // 5. Lưu lại các giá trị lọc vào model để View dùng
            model.SearchTerm = searchTerm;
            model.MinPrice = minPrice;
            model.MaxPrice = maxPrice;
            model.SortOrder = sortOrder;

            // 6. Sắp xếp
            switch (sortOrder)
            {
                case "name_asc":
                    products = products.OrderBy(p => p.ProductName);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.ProductName);
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.ProductPrice);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.ProductPrice);
                    break;
                default: // Mặc định
                    products = products.OrderBy(p => p.ProductName);
                    break;
            }

            // 7. Phân trang
            int pageNumber = (page ?? 1); // Trang hiện tại
            int pageSize = 2; // SỐ LƯỢNG SẢN PHẨM TRÊN 1 TRANG (Bạn có thể đổi số 2 này)

            model.Products = products.ToPagedList(pageNumber, pageSize);

            // 8. Trả về View
            return View(model);
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        // POST: Admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductID,CategoryID,ProductName,ProductDescription,ProductPrice,ProductImage")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,CategoryID,ProductName,ProductDescription,ProductPrice,ProductImage")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Thay 'Product' và 'db.Products' cho đúng với tên Model của bạn
            Product product = db.Products.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Trả về view "Delete.cshtml" kèm theo đối tượng product
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // --- BẮT ĐẦU SỬA Ở ĐÂY ---

            // 1. Tìm tất cả các "Chi tiết đơn hàng" (OrderDetails) liên quan đến sản phẩm này
            // !!! LƯU Ý: Bạn phải thay 'db.OrderDetails' và 'ProductId' 
            // cho đúng với tên bảng và tên cột khóa ngoại của bạn.
            var relatedOrderDetails = db.OrderDetails.Where(od => od.ProductID == id).ToList();

            // 2. XÓA tất cả các chi tiết đơn hàng đó
            if (relatedOrderDetails.Any())
            {
                db.OrderDetails.RemoveRange(relatedOrderDetails); // Xóa hết
            }

            // (Làm tương tự nếu có bảng "con" nào khác, ví dụ: "CartItems"...)

            // 3. Bây giờ mới xóa sản phẩm
            db.Products.Remove(product);

            // 4. Lưu tất cả thay đổi (xóa con VÀ xóa cha)
            db.SaveChanges();

            // --- KẾT THÚC SỬA ---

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
