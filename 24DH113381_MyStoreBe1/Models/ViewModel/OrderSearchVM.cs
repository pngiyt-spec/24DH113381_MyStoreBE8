using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH113381_MyStoreBe1.Models.ViewModel
{
    public class OrderSearchVM
    {
        public string SearchTerm { get; set; } // Tìm theo tên KH
        public string Status { get; set; } // Lọc theo trạng thái
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10; // 10 đơn hàng mỗi trang

        public List<Order> OrderList { get; set; }
        public OrderSearchVM()
        {
            OrderList = new List<Order>();
        }
        public PagedList.IPagedList<Order> Orders { get; set; }
    }
}