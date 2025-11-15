using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH113381_MyStoreBe1.Models.ViewModel // <-- Sửa lại tên dự án của bạn
{
    public class PersonalMenuVM
    {
        public bool IsLoggedIn { get; set; }
        public string Username { get; set; }
        public int CartCount { get; set; }
    }
}