using System.ComponentModel.DataAnnotations;

namespace _24DH113381_MyStoreBe1.Areas.Admin.ViewModels
{
    public class AdminLoginVM
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }
        [Display(Name = "Lưu tài khoản?")]
        public bool RememberMe { get; set; } // <-- THÊM DÒNG NÀY
    }
}