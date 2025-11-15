using _24DH113381_MyStoreBe1.Models;
using PagedList;
using System.Collections.Generic;

namespace _24DH113381_MyStoreBe1.Models.ViewModel
{
    // CODE GỐC (TỪ P3 SLIDE 244)
    public class HomeProductVM
    {
        public string SearchTerm { get; set; }
        public int? PageNumber { get; set; }
        public int PageSize { get; set; } = 6; // Hoặc 10 tùy slide

        public List<Product> FeaturedProducts { get; set; }
        public IPagedList<Product> NewProducts { get; set; }
    }
}