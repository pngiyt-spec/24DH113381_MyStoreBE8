using _24DH113381_MyStoreBe1.Models; // Model gốc của bạn
using PagedList.Mvc; // Thêm cho phân trang
using PagedList;     // Thêm cho phân trang

namespace _24DH113381_MyStoreBe1.Models.ViewModel
{
    public class ProductSearchVM
    {
        // 4.1. Tiêu chí search theo tên, mô tả
        public string SearchTerm { get; set; }

        // 4.2. Tiêu chí search theo giá
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // 4.3. Thứ tự sắp xếp
        public string SortOrder { get; set; }

        // 4.4. Các thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10; // Mặc định 10 sản phẩm 1 trang

        // 4.4. Danh sách sản phẩm đã phân trang
        // Sửa từ List<Product> thành IPagedList<Product>
        public IPagedList<Product> Products { get; set; }
    }
}