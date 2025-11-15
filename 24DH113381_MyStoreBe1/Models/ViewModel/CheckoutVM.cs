using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _24DH113381_MyStoreBe1.Models.ViewModel // <-- Sửa lại tên dự án của bạn nếu sai
{
    public class CheckoutVM
    {
        // Danh sách các món hàng trong giỏ
        public List<CartItem> CartItems { get; set; }

        // Thông tin khách hàng (lấy từ Customer)
        public int CustomerID { get; set; }
        public string Username { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; }

        // Thông tin đơn hàng (lấy từ Order)
        [Display(Name = "Ngày đặt hàng")]
        public DateTime OrderDate { get; set; }

        [Display(Name = "Tổng giá trị")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Trạng thái thanh toán")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Phương thức thanh toán")]
        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        [Display(Name = "Phương thức giao hàng")]
        [Required(ErrorMessage = "Vui lòng chọn phương thức giao hàng")]
        public string DeliveryMethod { get; set; }
    }
}