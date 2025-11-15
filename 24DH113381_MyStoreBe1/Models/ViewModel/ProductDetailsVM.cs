using PagedList;
using System.Collections.Generic;

namespace _24DH113381_MyStoreBe1.Models.ViewModel // <-- Sửa lại tên dự án của bạn
{
    public class ProductDetailsVM
    {
        public Product product { get; set; }
        public int quantity { get; set; } = 1; // Mặc định số lượng là 1

        // Danh sách 8 sản phẩm cùng danh mục
        public List<Product> RelatedProducts { get; set; }

        // Danh sách 8 sản phẩm bán chạy nhất cùng danh mục (có phân trang)
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 3;
        public IPagedList<Product> TopProducts { get; set; }
    }
}