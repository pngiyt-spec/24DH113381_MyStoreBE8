using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH113381_MyStoreBe1.Models.ViewModel
{
    public class CategoryStartVM
    {
        public string CategoryName { get; set; }
        public int ProductCount { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? AvgPrice { get; set; }
    }
}