using System;

namespace QLNhanSu.Common
{
    public static class CurrentUser
    {
        // Tên đăng nhập
        public static string TenDangNhap { get; set; }

        // Vai trò: Admin / NhanVien
        public static string VaiTro { get; set; }

        // Mã nhân viên
        public static int MaNV { get; set; }

        // Kiểm tra Admin
        public static bool IsAdmin
        {
            get
            {
                return !string.IsNullOrEmpty(VaiTro)
                    && VaiTro.Trim().Equals(
                        "Admin",
                        StringComparison.OrdinalIgnoreCase
                    );
            }
        }

        // Kiểm tra Nhân viên
        public static bool IsNhanVien
        {
            get
            {
                return !string.IsNullOrEmpty(VaiTro)
                    && VaiTro.Trim().Equals(
                        "NhanVien",
                        StringComparison.OrdinalIgnoreCase
                    );
            }
        }

        // Xóa thông tin khi đăng xuất
        public static void Logout()
        {
            TenDangNhap = null;
            VaiTro = null;
            MaNV = 0;
        }
    }
}