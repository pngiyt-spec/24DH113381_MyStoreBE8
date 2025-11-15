
using _24DH113381_MyStoreBe1.Models;
using PagedList;
using PagedList.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH113381_MyStore.Models.ViewModel
{
    public class AdminUserSearchVM
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10;
        // Dùng "User" hoặc "AdminUser" 
        public PagedList.IPagedList<User> AdminUsers { get; set; }
    }
}