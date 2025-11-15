using PagedList; // Thư viện vừa cài
using System.Collections.Generic;

namespace _24DH113381_MyStoreBe1.Models.ViewModel // <-- Nhớ sửa lại tên dự án của bạn
{
    public class CustomerSearchVM
    {
        // Tiêu chí tìm kiếm
        public string SearchTerm { get; set; }

        // Tiêu chí sắp xếp
        public string SortOrder { get; set; }

        // Thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; } = 1; // Mặc định là trang 1
        public int PageSize { get; set; } = 10; // Mặc định 10 khách hàng 1 trang

        // Kết quả (danh sách khách hàng đã phân trang)
        public IPagedList<Customer> Customers { get; set; }
    }
}