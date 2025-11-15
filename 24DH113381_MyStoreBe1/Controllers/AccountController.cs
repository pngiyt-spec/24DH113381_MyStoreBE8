using _24DH113381_MyStoreBe1.Models; 
using _24DH113381_MyStoreBe1.Models.ViewModel; 
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;


namespace _24DH113381_MyStoreBe1.Controllers
{

    public class AccountController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();
        private const string CustomerSession = "CustomerSession";

        // GET: Account/Register
        public ActionResult Register()
        {
            return View(new RegisterVM()); // Trả về View với model RegisterVM rỗng
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model) // Nhận vào RegisterVM
        {
            // Kiểm tra các Data Annotation [Required], [Compare]...
            if (ModelState.IsValid)
            {
                // 1. Kiểm tra xem Username đã tồn tại chưa
                var existingUser = db.Users.FirstOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }

                try
                {
                    // 2. Tạo tài khoản (User)
                    User user = new User();
                    user.Username = model.Username;
                    user.Password = model.Password;
                    user.UserRole = "C"; // 'C' là mã cho Customer
                    db.Users.Add(user);
                    db.SaveChanges();

                    // 3. Tạo thông tin khách hàng (Customer)
                    Customer customer = new Customer();
                    customer.Username = user.Username;
                    customer.CustomerName = model.CustomerName;
                    customer.CustomerPhone = model.CustomerPhone;
                    customer.CustomerEmail = model.CustomerEmail;
                    customer.CustomerAddress = model.CustomerAddress;
                    db.Customers.Add(customer);
                    db.SaveChanges();

                    // 4. Đăng nhập cho khách hàng luôn
                    Session[CustomerSession] = customer;
                    FormsAuthentication.SetAuthCookie(model.Username, false); // Lưu Cookie xác thực

                    return RedirectToAction("Index", "Home"); // Về trang chủ
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                }
            }

            return View(model); // Trả về form nếu có lỗi
        }

        // GET: Account/Login
        public ActionResult Login()
        {
            return View(new LoginVM()); // Trả về View với model LoginVM rỗng
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model) // Nhận vào LoginVM
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password && u.UserRole == "C");

                if (user != null)
                {
                    var customer = db.Customers.FirstOrDefault(c => c.Username == user.Username);
                    if (customer != null)
                    {
                        // Đăng nhập thành công
                        Session[CustomerSession] = customer; // Lưu vào Session
                        FormsAuthentication.SetAuthCookie(model.Username, false); // Lưu Cookie xác thực

                        return RedirectToAction("Index", "Home"); // Về trang chủ
                    }
                }

                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            }
            return View(model); // Trả về View với lỗi (nếu có)
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session[CustomerSession] = null; // Xóa Session khách hàng
            FormsAuthentication.SignOut(); // Xóa Cookie xác thực
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/PurchaseHistory
        public ActionResult PurchaseHistory()
        {
            var customer = Session["CustomerSession"] as Customer;
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = db.Orders
                           .Where(o => o.CustomerID == customer.CustomerID)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return View(orders);
        }
        // GET: Account/ProfileInfo
        [Authorize] // Bắt buộc phải đăng nhập
        public ActionResult ProfileInfo()
        {
            // 1. Kiểm tra xem khách hàng đã đăng nhập chưa (dùng FormsAuthentication)
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Lấy thông tin Customer từ Username
            var customer = db.Customers.FirstOrDefault(c => c.Username == User.Identity.Name);
            if (customer == null)
            {
                // Nếu User đã đăng nhập nhưng không có thông tin Customer (lỗi hiếm gặp)
                return RedirectToAction("Index", "Home");
            }

            // 3. Gửi thông tin Customer sang View
            return View(customer);
        }
        // GET: Account/UpdateProfile
        [Authorize] // Bắt buộc phải đăng nhập
        public ActionResult UpdateProfile()
        {
            // 1. Lấy thông tin Customer đang đăng nhập
            var customer = db.Customers.FirstOrDefault(c => c.Username == User.Identity.Name);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Tạo ViewModel từ thông tin Customer
            var model = new UpdateProfileVM
            {
                CustomerName = customer.CustomerName,
                CustomerPhone = customer.CustomerPhone,
                CustomerEmail = customer.CustomerEmail,
                CustomerAddress = customer.CustomerAddress
            };

            // 3. Gửi ViewModel sang View
            return View(model);
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(UpdateProfileVM model)
        {
            if (ModelState.IsValid) // Kiểm tra Data Annotations
            {
                try
                {
                    // 1. Lấy Customer từ DB
                    var customer = db.Customers.FirstOrDefault(c => c.Username == User.Identity.Name);
                    if (customer == null)
                    {
                        return HttpNotFound();
                    }

                    // 2. Cập nhật thông tin từ ViewModel
                    customer.CustomerName = model.CustomerName;
                    customer.CustomerPhone = model.CustomerPhone;
                    customer.CustomerEmail = model.CustomerEmail;
                    customer.CustomerAddress = model.CustomerAddress;

                    // 3. Lưu thay đổi vào DB
                    db.Entry(customer).State = EntityState.Modified;
                    db.SaveChanges();

                    // 4. Cập nhật lại Session (Quan trọng!)
                    Session["CustomerSession"] = customer;

                    // 5. Chuyển hướng về trang Thông tin tài khoản
                    return RedirectToAction("ProfileInfo");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                }
            }

            // Nếu có lỗi, hiển thị lại form
            return View(model);
        }
        // GET: Account/ChangePassword
        [Authorize] // Bắt buộc phải đăng nhập
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordVM());
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid) // Kiểm tra [Required], [Compare]
            {
                return View(model);
            }

            try
            {
                // 1. Lấy User từ DB
                var user = db.Users.FirstOrDefault(u => u.Username == User.Identity.Name);
                if (user == null)
                {
                    return HttpNotFound();
                }

                // 2. Kiểm tra Mật khẩu cũ
                if (user.Password != model.OldPassword)
                {
                    ModelState.AddModelError("OldPassword", "Mật khẩu cũ không chính xác.");
                    return View(model);
                }

                // 3. Cập nhật Mật khẩu mới
                user.Password = model.NewPassword;
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();

                // 4. (Tùy chọn) Gửi thông báo thành công
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";

                // 5. Chuyển hướng về trang Thông tin tài khoản
                return RedirectToAction("ProfileInfo");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
            }

            // Nếu có lỗi, hiển thị lại form
            return View(model);
        }

    }
}
