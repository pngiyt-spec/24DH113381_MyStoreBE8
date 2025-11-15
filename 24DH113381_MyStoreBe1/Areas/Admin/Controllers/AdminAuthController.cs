using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security; // Cho FormsAuthentication
using _24DH113381_MyStoreBe1.Models; // Để truy cập MyStoreEntities
using _24DH113381_MyStoreBe1.Areas.Admin.ViewModels; // Để truy cập AdminLoginVM

namespace _24DH113381_MyStoreBe1.Areas.Admin.Controllers
{
   
    public class AdminAuthController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/AdminAuth/Login
        public ActionResult Login()
        {
            return View();
        }
        // POST: Admin/AdminAuth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AdminLoginVM model)
        {
            if (ModelState.IsValid)
            {
                // Tìm user trong database
                // Logic này giống hệt phần Customer
                var user = db.Users.SingleOrDefault(u => u.Username == model.Username && u.Password == model.Password);

                if (user != null)
                {
                    // ---- ĐIỂM KHÁC BIỆT ----
                    // Kiểm tra vai trò (Role)
                    if (user.UserRole == "Admin")
                    {
                        // Tạo cookie xác thực
                        FormsAuthentication.SetAuthCookie(user.Username, false); // false = không lưu cookie

                        // Chuyển hướng đến trang quản lý (ví dụ: Customers)
                        return RedirectToAction("Index", "Customers");
                    }
                    else
                    {
                        // Nếu là "User" hoặc vai trò khác, không cho vào
                        ModelState.AddModelError("", "Tài khoản này không có quyền truy cập Admin.");
                    }
                }
                else
                {
                    // Sai username hoặc password
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }

            // Nếu có lỗi, hiển thị lại form
            return View(model);
        }// GET: Admin/AdminAuth/Logout
        public ActionResult Logout()
        {
            // Xóa cookie xác thực
            FormsAuthentication.SignOut();

            // Chuyển hướng về trang đăng nhập
            return RedirectToAction("Login", "AdminAuth");
        }
    }
}