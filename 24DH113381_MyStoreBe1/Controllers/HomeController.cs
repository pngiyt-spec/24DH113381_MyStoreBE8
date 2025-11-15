using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using PagedList; // Để dùng được .ToPagedList()
using _24DH113381_MyStoreBe1.Models;
using _24DH113381_MyStoreBe1.Models.ViewModel;

namespace _24DH113381_MyStoreBe1.Controllers
{

    public class HomeController : Controller
    {
        // Khai báo database context
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Home/Index
        // (Hãy chắc chắn bạn đã có using System.Data.Entity; và using ...Models.ViewModel; ở đầu file)

        // CODE GỐC (TỪ P3 SLIDE 244)
        public ActionResult Index(string searchTerm, int? page)
        {
            var model = new HomeProductVM();
            model.SearchTerm = searchTerm;

            var products = db.Products.Include(p => p.Category).AsQueryable();

            // Tìm kiếm (nếu có)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p => p.ProductName.Contains(searchTerm) ||
                                               p.ProductDescription.Contains(searchTerm) ||
                                               p.Category.CategoryName.Contains(searchTerm));
            }

            // Lấy 10 sản phẩm bán chạy nhất (Nổi bật)
            model.FeaturedProducts = products
                .OrderByDescending(p => p.OrderDetails.Count())
                .Take(10)
                .ToList();

            // Lấy các sản phẩm còn lại (Mới) và phân trang
            // (Logic này có thể khác nhau, đây là 1 cách làm)
            var newProductQuery = products.OrderByDescending(p => p.ProductID);
            int pageNumber = (page ?? 1);
            int pageSize = 6; // Số sản phẩm mỗi trang

            model.NewProducts = newProductQuery.ToPagedList(pageNumber, pageSize);

            return View(model);
        }

        // ... (Giữ nguyên các hàm About, Contact nếu có) ...
        public ActionResult ProductDetails(int? id, int? quantity, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); //
            }
            Product pro = db.Products.Find(id); //
            if (pro == null)
            {
                return HttpNotFound(); //
            }

            // Lấy tất cả sản phẩm cùng danh mục (trừ sản phẩm hiện tại)
            var products = db.Products.Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID).AsQueryable(); //

            ProductDetailsVM model = new ProductDetailsVM(); //

            // Phân trang cho TopProducts
            int pageNumber = page ?? model.PageNumber; //
            int pageSize = model.PageSize; //

            model.product = pro; // Gán sản phẩm chính

            // Lấy 8 sản phẩm liên quan (slider)
            model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToList(); //

            // Lấy 8 sản phẩm bán chạy cùng danh mục (phân trang)
            model.TopProducts = products.OrderByDescending(p => p.OrderDetails.Count()).Take(8).ToPagedList(pageNumber, pageSize); //

            if (quantity.HasValue)
            {
                model.quantity = quantity.Value; //
            }

            return View(model); //
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [ChildActionOnly] // Đánh dấu đây là action chỉ để gọi từ View
        public ActionResult CategoryMenu()
        {
            // Lấy danh sách danh mục từ DB
            var db = new MyStoreEntities();
            var categories = db.Categories.ToList();

            // Trả về một Partial View (Chúng ta sẽ tạo file này ở bước 2)
            return PartialView("_CategoryMenuPV", categories);
        }
        // GET: Home/ProductList/5
        public ActionResult ProductList(int categoryId)
        {
            // Lấy danh sách sản phẩm thuộc danh mục (categoryId) được chọn
            var products = db.Products.Where(p => p.CategoryID == categoryId).ToList();

            // Lấy tên danh mục để hiển thị tiêu đề
            var category = db.Categories.Find(categoryId);
            if (category != null)
            {
                ViewBag.CategoryName = category.CategoryName;
            }

            // Gửi danh sách sản phẩm qua View
            return View(products);
        }
        // GET: Home/ProductDetails/5
public ActionResult ProductDetail(int? id, int? quantity, int? page)
{
    if (id == null)
    {
        return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
    }

    Product pro = db.Products.Find(id);
    if (pro == null)
    {
        return HttpNotFound();
    }

    // Tạo ViewModel
    ProductDetailsVM model = new ProductDetailsVM();
    model.product = pro;

    if (quantity.HasValue)
    {
        model.quantity = quantity.Value;
    }

    // Lấy tất cả sản phẩm cùng danh mục (trừ sản phẩm đang xem)
    var products = db.Products.Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID).AsQueryable();

    // Lấy 8 sản phẩm liên quan (sắp xếp theo ID)
    model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToList();

    // Lấy 8 sản phẩm bán chạy nhất (phân trang, 3 sp / trang)
    int pageNumber = (page ?? 1);
    int pageSize = 3; 
    model.TopProducts = products.OrderByDescending(p => p.OrderDetails.Count()).Take(8).ToPagedList(pageNumber, pageSize);

    return View(model);
}
    }
}