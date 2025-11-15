using _24DH113381_MyStoreBe1.Models;
using _24DH113381_MyStoreBe1.Models.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;


namespace _24DH112685_MyStore.Controllers
{
    public class OrderController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        private CartService GetCartService()
        {
            return new CartService(this.Session);
        }

        // GET: Order/Checkout
        [Authorize]
        public ActionResult Checkout()
        {
            var cart = GetCartService().GetCart();
            if (cart.Items == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);

            var model = new CheckoutVM
            {
                CartItems = cart.Items.ToList(),
                TotalAmount = cart.TotalValue(),
                OrderDate = DateTime.Now,
                DeliveryAddress = customer.CustomerAddress, // <-- SỬA 3: Lấy từ CustomerAddress
                CustomerID = customer.CustomerID,
                Username = customer.Username
            };

            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = GetCartService().GetCart();

            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
                var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);

                if (model.PaymentMethod == "PayPal")
                {
                    return RedirectToAction("PaymentWithPaypal", "Paypal", model);
                }

                Order order = new Order();
                order.CustomerID = customer.CustomerID;
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.TotalValue();
                order.PaymentStatus = model.PaymentStatus ?? "Chưa thanh toán";
                order.PaymentMethod = model.PaymentMethod;
                order.DeliveryMethod = model.DeliveryMethod; // <-- SỬA 4: Dùng tên DeliveryMethod
                order.DeliveryAddress = model.DeliveryAddress; // <-- SỬA 5: Dùng tên AddressDelivery

                db.Orders.Add(order);
                db.SaveChanges();

                foreach (var item in cart.Items)
                {
                    OrderDetail orderDetail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    };
                    db.OrderDetails.Add(orderDetail);
                }
                db.SaveChanges();

                GetCartService().ClearCart();

                return RedirectToAction("OrderSuccess", new { id = order.OrderID });
            }

            model.CartItems = cart.Items.ToList();
            return View(model);
        }

        // GET: Order/OrderSuccess
        public ActionResult OrderSuccess(int id)
        {
            var order = db.Orders.Include("OrderDetails.Product")
                           .SingleOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // GET: Order/MyOrder
        [Authorize]
        public ActionResult MyOrder()
        {
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);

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