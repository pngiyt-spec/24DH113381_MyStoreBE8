using _24DH113381_MyStoreBe1.Models; 
using _24DH113381_MyStoreBe1.Models.ViewModel;
using System.Linq;
using System.Web.Mvc;
using PagedList;
using System.Collections.Generic;

namespace _24DH113381_MyStoreBe1.Controllers
{
    public class CartController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities(); //

        // Hàm private để lấy dịch vụ giỏ hàng từ Session
        private CartService GetCartService()
        {
            return new CartService(Session); //
        }

        // GET: Cart/Index (Action cho giỏ hàng nâng cao - Slide 2.2)
        // Hiển thị giỏ hàng gom nhóm theo danh mục
        public ActionResult Index(int? page)
        {
            var cart = GetCartService().GetCart();
            var products = db.Products.ToList(); // Lấy tất cả sản phẩm
            var similarProducts = new List<Product>();

            if (cart.Items != null && cart.Items.Any())
            {
                // Lấy các sản phẩm cùng danh mục với sp trong giỏ
                // Trừ các sản phẩm đã có trong giỏ
                similarProducts = products.Where(p => cart.Items.Any(ci => ci.Category == p.Category.CategoryName)
                                                   && !cart.Items.Any(ci => ci.ProductID == p.ProductID))
                                          .ToList(); //
            }

            // Phân trang cho similarProducts
            int pageNumber = page ?? cart.PageNumber; //
            int pageSize = cart.PageSize; //
            cart.SimilarProducts = similarProducts.OrderBy(p => p.ProductID).ToPagedList(pageNumber, pageSize); //

            return View(cart); //
        }

        // Action thêm sản phẩm vào giỏ (link từ BE 5)
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            var product = db.Products.Find(id); //
            if (product != null)
            {
                var cartService = GetCartService();
                cartService.GetCart().AddItem(
                    product.ProductID,
                    product.ProductName,
                    product.Category.CategoryName, // Thêm category cho giỏ nâng cao
                    product.ProductImage,
                    product.ProductPrice,
                    quantity); //
            }
            return RedirectToAction("Index"); // Quay về trang giỏ hàng
        }

        // Action xóa sản phẩm khỏi giỏ
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id); //
            return RedirectToAction("Index"); //
        }

        // Action làm trống giỏ hàng
        public ActionResult ClearCart()
        {
            var cartService = GetCartService();
            cartService.ClearCart(); //
            return RedirectToAction("Index"); //
        }

        // Action cập nhật số lượng (dùng POST)
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            cartService.GetCart().UpdateQuantity(id, quantity); //
            return RedirectToAction("Index"); //
        }
    }
}