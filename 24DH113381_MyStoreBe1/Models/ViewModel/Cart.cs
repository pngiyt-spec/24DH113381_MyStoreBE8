using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
namespace _24DH113381_MyStoreBe1.Models.ViewModel
{
    public class Cart
    {
        private List<CartItem> items = new List<CartItem>(); //
        public IEnumerable<CartItem> Items => items;

        // Thêm sản phẩm vào giỏ (đã cập nhật cho giỏ hàng nâng cao)
        public void AddItem(int productId, string productName, string category, string productImage, decimal unitPrice, int quantity)
        {
            var existingItem = items.FirstOrDefault(i => i.ProductID == productId);
            if (existingItem == null)
            {
                items.Add(new CartItem
                {
                    ProductID = productId,
                    ProductImage = productImage,
                    ProductName = productName,
                    Category = category, 
                    UnitPrice = unitPrice,
                    Quantity = quantity
                });
            }
            else
            {
                existingItem.Quantity += quantity;
            }
        }

        // Xóa sản phẩm khỏi giỏ
        public void RemoveItem(int productId)
        {
            items.RemoveAll(i => i.ProductID == productId);
        }

        // Tính tổng giá trị giỏ hàng
        public decimal TotalValue()
        {
            return items.Sum(i => i.TotalPrice);
        }

        // Làm trống giỏ hàng
        public void clear()
        {
            items.Clear();
        }

        // Cập nhật số lượng
        public void UpdateQuantity(int productId, int quantity)
        {
            var item = items.FirstOrDefault(i => i.ProductID == productId);
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
            }
        }

        // ---- Phần nâng cao (Slide 2.2) ----

        // Nhóm sản phẩm theo Category
        public List<IGrouping<string, CartItem>> GroupedItems => items.GroupBy(i => i.Category).ToList(); //

        // Thuộc tính phân trang cho sản phẩm tương tự
        public int PageNumber { get; set; } = 1; //
        public int PageSize { get; set; } = 6; //

        // Danh sách sản phẩm cùng danh mục với các sản phẩm trong giỏ
        public PagedList.IPagedList<Product> SimilarProducts { get; set; } //
    }
}